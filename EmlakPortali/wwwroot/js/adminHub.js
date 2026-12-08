var connection = new signalR.HubConnectionBuilder().withUrl("/emlakHub").withAutomaticReconnect().build();

function UpdateUnreadCount() {
    $.ajax({
        url: "/Admin/GetUnreadCount",
        method: "Get",
        success: function (count) {
            $("#msgBadge").html(count > 0 ? count : "");
            $("#lblUnread").html(count);
        }
    });
}

function AddToFeed(icon, color, html) {
    var time = new Date().toLocaleTimeString("tr-TR");
    $("#liveFeedEmpty").remove();
    $("#liveFeed").prepend('<li class="list-group-item"><i class="fas ' + icon + ' text-' + color + ' mr-2"></i>' + html + '<span class="float-right small text-muted">' + time + '</span></li>');
}

function ShowToast(html, link) {
    var toast = $('<a class="alert alert-info shadow d-block" style="position:fixed;top:80px;right:20px;z-index:9999;min-width:280px;max-width:360px;"><i class="fas fa-bell mr-2"></i>' + html + '</a>');
    if (link) {
        toast.attr("href", link);
    }
    $("body").append(toast);
    setTimeout(function () { toast.fadeOut(500, function () { toast.remove(); }); }, 6000);
}

function EscapeHtml(text) {
    return $("<div>").text(text).html();
}

connection.on("NewMessage", function (conversationId, fullName, listingTitle, text, time) {
    var html = "<b>" + EscapeHtml(fullName) + "</b> (" + EscapeHtml(listingTitle) + "): " + EscapeHtml(text);
    if (window.location.pathname != "/Message/Chat/" + conversationId) {
        ShowToast(html, "/Message/Chat/" + conversationId);
    }
    AddToFeed("fa-envelope", "warning", '<a href="/Message/Chat/' + conversationId + '">' + html + '</a>');
    setTimeout(UpdateUnreadCount, 500);
});

connection.on("NewUser", function (fullName) {
    var html = "<b>" + EscapeHtml(fullName) + "</b> siteye üye oldu.";
    ShowToast(html, "/User");
    AddToFeed("fa-user-plus", "success", html);
    $("#lblUserCount").html(parseInt($("#lblUserCount").html()) + 1);
});

connection.on("NewFavorite", function (fullName, listingTitle) {
    var html = "<b>" + EscapeHtml(fullName) + "</b>, <i>" + EscapeHtml(listingTitle) + "</i> ilanını favorilerine ekledi.";
    ShowToast(html);
    AddToFeed("fa-heart", "danger", html);
    $("#lblFavoriteCount").html(parseInt($("#lblFavoriteCount").html()) + 1);
});

connection.on("OnlineAdminCount", function (count) {
    $("#onlineAdmin").html(count);
});

connection.onreconnecting(function () {
    $("#hubStatus").removeClass("text-success").addClass("text-secondary");
});

connection.onreconnected(function () {
    $("#hubStatus").removeClass("text-secondary").addClass("text-success");
});

connection.start().then(function () {
    $("#hubStatus").removeClass("text-secondary").addClass("text-success");
}).catch(function (err) {
    console.log(err.toString());
});

$(document).ready(function () {
    UpdateUnreadCount();
});
