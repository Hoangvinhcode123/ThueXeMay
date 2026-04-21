/**
 * THUE XE MAY - Booking Form JavaScript
 * Auto-calculate days and total price
 */

document.addEventListener('DOMContentLoaded', function () {
    // Get form elements
    const ngayThueInput = document.getElementById('ngayThue');
    const ngayTraInput = document.getElementById('ngayTra');
    const soNgayEl = document.getElementById('soNgay');
    const tongTienEl = document.getElementById('tongTien');
    const giaTheoNgayEl = document.getElementById('giaTheoNgay');

    // Get price from data attribute
    const giaTheoNgay = parseInt(giaTheoNgayEl?.dataset.gia || '0');

    // Set min date for date pickers (today)
    const today = new Date().toISOString().split('T')[0];
    if (ngayThueInput) ngayThueInput.min = today;
    if (ngayTraInput) ngayTraInput.min = today;

    // Calculate total function
    function tinhTongTien() {
        if (!ngayThueInput?.value || !ngayTraInput?.value) return;

        const ngayThue = new Date(ngayThueInput.value);
        const ngayTra = new Date(ngayTraInput.value);

        // Validate dates
        if (ngayTra < ngayThue) {
            ngayTraInput.setCustomValidity('Ngày trả phải sau hoặc bằng ngày thuê');
            return;
        } else {
            ngayTraInput.setCustomValidity('');
        }

        // Calculate days
        const diffTime = ngayTra - ngayThue;
        const soNgay = Math.ceil(diffTime / (1000 * 60 * 60 * 24));

        // Minimum 1 day
        const finalSoNgay = soNgay < 1 ? 1 : soNgay;

        // Calculate total
        const tongTien = finalSoNgay * giaTheoNgay;

        // Update UI
        if (soNgayEl) soNgayEl.textContent = finalSoNgay;
        if (tongTienEl) {
            tongTienEl.textContent = tongTien.toLocaleString('vi-VN') + ' VNĐ';
        }

        // Update hidden field for form submission
        const tongTienHidden = document.getElementById('tongTienHidden');
        if (tongTienHidden) tongTienHidden.value = tongTien;
    }

    // Event listeners
    if (ngayThueInput) {
        ngayThueInput.addEventListener('change', function () {
            // Update min date for NgayTra
            if (ngayTraInput) ngayTraInput.min = this.value;
            tinhTongTien();
        });
    }

    if (ngayTraInput) {
        ngayTraInput.addEventListener('change', tinhTongTien);
    }

    // Initial calculation
    tinhTongTien();
});

/**
 * Stepper functionality for multi-step form
 */
function initStepper() {
    const steps = document.querySelectorAll('.step');
    const stepContents = document.querySelectorAll('.step-content');
    const nextBtns = document.querySelectorAll('.btn-next');
    const prevBtns = document.querySelectorAll('.btn-prev');

    let currentStep = 0;

    function showStep(stepIndex) {
        steps.forEach((step, index) => {
            step.classList.toggle('active', index === stepIndex);
            step.classList.toggle('completed', index < stepIndex);
        });

        stepContents.forEach((content, index) => {
            content.classList.toggle('active', index === stepIndex);
        });
    }

    nextBtns.forEach(btn => {
        btn.addEventListener('click', () => {
            if (currentStep < steps.length - 1) {
                currentStep++;
                showStep(currentStep);
            }
        });
    });

    prevBtns.forEach(btn => {
        btn.addEventListener('click', () => {
            if (currentStep > 0) {
                currentStep--;
                showStep(currentStep);
            }
        });
    });
}

/**
 * Show/hide password toggle
 */
function initPasswordToggle() {
    const toggleBtns = document.querySelectorAll('.password-toggle');

    toggleBtns.forEach(btn => {
        btn.addEventListener('click', function () {
            const input = this.closest('.password-wrapper')?.querySelector('input');
            if (input) {
                const type = input.type === 'password' ? 'text' : 'password';
                input.type = type;
                this.textContent = type === 'password' ? '👁️' : '👁️‍🗨️';
            }
        });
    });
}

/**
 * Auto-dismiss alerts
 */
function initAutoDismissAlerts() {
    const alerts = document.querySelectorAll('.alert[data-auto-dismiss]');

    alerts.forEach(alert => {
        const delay = parseInt(alert.dataset.autoDismiss) || 5000;
        setTimeout(() => {
            alert.style.opacity = '0';
            alert.style.transform = 'translateY(-10px)';
            setTimeout(() => alert.remove(), 300);
        }, delay);
    });
}

// Initialize all
initPasswordToggle();
initAutoDismissAlerts();
