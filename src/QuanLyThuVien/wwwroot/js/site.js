// Hộp thoại xác nhận cho các form có thuộc tính data-confirm (xóa, khóa, trả sách...)
document.addEventListener('submit', function (e) {
    const form = e.target;
    const msg = form.getAttribute && form.getAttribute('data-confirm');
    if (msg && !confirm(msg)) {
        e.preventDefault();
    }
});

// Tự ẩn thông báo sau 6 giây
setTimeout(function () {
    document.querySelectorAll('.alert-dismissible').forEach(function (el) {
        if (window.bootstrap) bootstrap.Alert.getOrCreateInstance(el).close();
    });
}, 6000);
