// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Professional animation and UI enhancement functions
document.addEventListener('DOMContentLoaded', function () {
    // Initialize animations for elements with animation classes
    initAnimations();
    
    // Apply enhanced form styling and validation
    enhanceForms();
    
    // Enable smooth scrolling
    enableSmoothScroll();
    
    // Initialize tooltips and popovers if Bootstrap is available
    
    if (typeof bootstrap !== 'undefined' && bootstrap.Tooltip) {
    
        initTooltipsAndPopovers();
    }
    
    // Add animation to cards and UI elements
    animateUIElements();
});

/**
 * Initialize animations for elements with animation classes
 */
function initAnimations() {
    // Find all elements with animation classes
    const animatedElements = document.querySelectorAll('.fade-in, .slide-in, .bounce, .scale-in');
    
    // Create an intersection observer
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            // If element is in viewport
            if (entry.isIntersecting) {
                entry.target.style.opacity = '1';
                entry.target.style.transform = 'translateY(0)';
                observer.unobserve(entry.target);
            }
        });
    }, { threshold: 0.1 });
    
    // Observe each element
    animatedElements.forEach(el => {
        el.style.opacity = '0';
        el.style.transform = 'translateY(20px)';
        el.style.transition = 'opacity 0.5s ease, transform 0.5s ease';
        observer.observe(el);
    });
}

/**
 * Apply enhanced styling to form elements
 */
function enhanceForms() {
    // Add floating label behavior
    const formInputs = document.querySelectorAll('.form-control');
    
    formInputs.forEach(input => {
        // Add focus animation
        input.addEventListener('focus', function() {
            this.parentElement.classList.add('focused');
        });
        
        input.addEventListener('blur', function() {
            this.parentElement.classList.remove('focused');
            
            // Add 'has-value' class if input has a value
            if (this.value.trim() !== '') {
                this.classList.add('has-value');
            } else {
                this.classList.remove('has-value');
            }
        });
        
        // Check initial state
        if (input.value.trim() !== '') {
            input.classList.add('has-value');
        }
    });
    
    // Add custom validation styling
    const forms = document.querySelectorAll('form');
    forms.forEach(form => {
        form.addEventListener('submit', function(e) {
            if (!form.checkValidity()) {
                e.preventDefault();
                e.stopPropagation();
            }
            
            form.classList.add('was-validated');
        });
    });
}

/**
 * Enable smooth scrolling for anchor links
 */
function enableSmoothScroll() {
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function(e) {
            e.preventDefault();
            
            const targetId = this.getAttribute('href');
            if (targetId === '#') return;
            
            const targetElement = document.querySelector(targetId);
            if (targetElement) {
                window.scrollTo({
                    top: targetElement.offsetTop - 70, // Adjust for header height
                    behavior: 'smooth'
                });
            }
        });
    });
}

/**
 * Initialize Bootstrap tooltips and popovers if available
 */
function initTooltipsAndPopovers() {
    // Initialize tooltips
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function(tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });
    
    // Initialize popovers
    const popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="popover"]'));
    popoverTriggerList.map(function(popoverTriggerEl) {
        return new bootstrap.Popover(popoverTriggerEl);
    });
}

/**
 * Add hover animations to cards and UI elements
 */
function animateUIElements() {
    // Add hover effect to cards
    const cards = document.querySelectorAll('.card');
    cards.forEach(card => {
        card.addEventListener('mouseenter', function() {
            this.style.transform = 'translateY(-5px)';
            this.style.boxShadow = '0 10px 20px rgba(0,0,0,0.1)';
        });
        
        card.addEventListener('mouseleave', function() {
            this.style.transform = 'translateY(0)';
            this.style.boxShadow = '0 4px 6px rgba(0,0,0,0.1)';
        });
    });
    
    // Add ripple effect to buttons
    const buttons = document.querySelectorAll('.btn');
    buttons.forEach(button => {
        button.addEventListener('click', function(e) {
            const rect = this.getBoundingClientRect();
            const x = e.clientX - rect.left;
            const y = e.clientY - rect.top;
            
            const ripple = document.createElement('span');
            ripple.classList.add('ripple-effect');
            ripple.style.left = x + 'px';
            ripple.style.top = y + 'px';
            
            this.appendChild(ripple);
            
            setTimeout(() => {
                ripple.remove();
            }, 600);
        });
    });
}

/**
 * Show a loading spinner in the target element
 * @param {string} targetSelector - CSS selector for the target element
 * @param {boolean} show - Whether to show or hide the spinner
 */
function showLoadingSpinner(targetSelector, show) {
    const targetElement = document.querySelector(targetSelector);
    if (!targetElement) return;
    
    if (show) {
        // Create and show spinner
        const spinner = document.createElement('div');
        spinner.classList.add('spinner');
        spinner.id = 'loading-spinner';
        
        // Clear contents and add spinner
        targetElement.innerHTML = '';
        targetElement.appendChild(spinner);
    } else {
        // Remove spinner if it exists
        const spinner = document.getElementById('loading-spinner');
        if (spinner) {
            spinner.remove();
        }
    }
}

/**
 * Create a toast notification
 * @param {string} message - Notification message
 * @param {string} type - Type of notification (success, error, warning, info)
 * @param {number} duration - Duration in milliseconds
 */
function showToast(message, type = 'info', duration = 3000) {
    // Create toast container if it doesn't exist
    let toastContainer = document.getElementById('toast-container');
    if (!toastContainer) {
        toastContainer = document.createElement('div');
        toastContainer.id = 'toast-container';
        toastContainer.style.position = 'fixed';
        toastContainer.style.top = '20px';
        toastContainer.style.right = '20px';
        toastContainer.style.zIndex = '9999';
        document.body.appendChild(toastContainer);
    }
    
    // Create toast element
    const toast = document.createElement('div');
    toast.classList.add('toast', 'scale-in');
    toast.classList.add(`toast-${type}`);
    toast.innerHTML = `
        <div class="toast-content">
            <span class="toast-message">${message}</span>
        </div>
    `;
    
    // Add styles
    toast.style.backgroundColor = type === 'success' ? '#1cc88a' :
                                  type === 'error' ? '#e74a3b' :
                                  type === 'warning' ? '#f6c23e' : '#4e73df';
    toast.style.color = 'white';
    toast.style.padding = '12px 20px';
    toast.style.borderRadius = '4px';
    toast.style.marginBottom = '10px';
    toast.style.boxShadow = '0 4px 12px rgba(0,0,0,0.15)';
    toast.style.minWidth = '200px';
    
    // Add to container
    toastContainer.appendChild(toast);
    
    // Remove after duration
    setTimeout(() => {
        toast.classList.add('fade-out');
        setTimeout(() => {
            toast.remove();
        }, 300);
    }, duration);
}

// Improved async form validation
function validateFormAsync(form) {
    const inputs = form.querySelectorAll('input[required], textarea[required]');
    return Array.from(inputs).every(input => input.value.trim() !== '');
}

document.addEventListener('submit', function(event) {
    const form = event.target;
    if (!validateFormAsync(form)) {
        event.preventDefault();
        alert("Please fill all required fields.");
    }
});

// Autocomplete suggestions for vehicle make/model
const vehicleSuggestions = ['Toyota', 'Honda', 'Ford', 'BMW', 'Tesla', 'Maruti', 'Hyundai'];
function setupAutocomplete() {
    const input = document.getElementById('vehicleMakeModel');
    if (!input) return;

    input.addEventListener('input', () => {
        const suggestions = vehicleSuggestions.filter(item =>
            item.toLowerCase().includes(input.value.toLowerCase())
        );

        let suggestionBox = document.getElementById('suggestionBox');
        if (!suggestionBox) {
            suggestionBox = document.createElement('div');
            suggestionBox.id = 'suggestionBox';
            input.parentNode.appendChild(suggestionBox);
        }
        
        suggestionBox.innerHTML = suggestions
            .map(s => `<div class="suggestion-item">${s}</div>`)
            .join('');

        suggestionBox.querySelectorAll('.suggestion-item').forEach(item => {
            item.addEventListener('click', () => {
                input.value = item.textContent;
                suggestionBox.innerHTML = '';
            });
        });
    });
}

document.addEventListener('DOMContentLoaded', setupAutocomplete);
