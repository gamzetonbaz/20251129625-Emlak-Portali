var connection = new signalR.HubConnectionBuilder().withUrl("/emlakHub").withAutomaticReconnect().build();

function UpdateUserUnreadCount() {
    $.ajax({
        url: "/Profile/UnreadCount",
        method: "Get",
        success: function (count) {
            $(".userMsgBadge").html(count > 0 ? count : "");
        }
    });
}

function ShowUserToast(text, link) {
    var toast = $('<a class="alert alert-primary shadow d-block text-decoration-none" style="position:fixed;top:70px;right:20px;z-index:9999;min-width:280px;max-width:360px;"></a>');
    toast.attr("href", link);
    toast.append('<b><i class="fas fa-envelope"></i> Gamze Emlak size yazdı</b><br />');
    toast.append($("<span>").text(text));
    $("body").append(toast);
    setTimeout(function () { toast.fadeOut(500, function () { toast.remove(); }); }, 6000);
}

connection.on("ReceiveMessage", function (conversationId, text, time) {
    if (typeof AddBubble === "function" && typeof conversationId !== "undefined" && window.currentConversationId == conversationId) {
        AddBubble(text, time, false);
        $.post("/Profile/MarkRead/" + conversationId);
    } else {
        ShowUserToast(text, "/Profile/Chat/" + conversationId);
        UpdateUserUnreadCount();
    }
});

connection.start().catch(function (err) {
    console.log(err.toString());
});

$(document).ready(function () {
    UpdateUserUnreadCount();
});
