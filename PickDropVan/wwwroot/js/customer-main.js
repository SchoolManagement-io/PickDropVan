// Customer Main Page JavaScript

// Global simulation mode flag
const simulationMode = true;

// Initialize on document ready
document.addEventListener('DOMContentLoaded', function() {
    // Setup UI event handlers
    setupEventListeners();
    
    // Initialize the map
    initMap();
    
    // Load active requests
    loadActiveRequests();
    
    // Initialize weather widget
    loadWeatherData();
    
    // Initialize AI scanner in simulation mode
    initializeAIScanner();
    
    // Update current time
    updateCurrentTime();
    setInterval(updateCurrentTime, 60000);
    
    // Simulate loading top service providers
    loadTopServiceProviders();
});

// Initialize AI scanner with simulation capabilities
function initializeAIScanner() {
    console.log("Initializing AI scanner in simulation mode");
    
    // Listen for simulation ready event
    document.addEventListener('simulationReady', function(event) {
        console.log("Simulation mode ready:", event.detail);
        
        // Setup scanner UI components
        setupScannerComponents();
    });
}

// Setup scanner components
function setupScannerComponents() {
    const video = document.getElementById('scan-video');
    const canvas = document.getElementById('scan-canvas');
    const captureBtn = document.getElementById('capture-image');
    const switchCameraBtn = document.getElementById('switch-camera');
    const newScanBtn = document.getElementById('new-scan');
    const requestServiceBtn = document.getElementById('request-service-from-scan');
    
    if (!video || !canvas) return;
    
    let facingMode = 'environment'; // Start with rear camera
    
    // Switch camera button
    if (switchCameraBtn) {
        switchCameraBtn.addEventListener('click', function() {
            facingMode = facingMode === 'environment' ? 'user' : 'environment';
            startCamera();
        });
    }
    
    // Capture button
    if (captureBtn) {
        captureBtn.addEventListener('click', function() {
            captureImage();
        });
    }
    
    // New scan button
    if (newScanBtn) {
        newScanBtn.addEventListener('click', function() {
            resetScan();
        });
    }
    
    // Request service button
    if (requestServiceBtn) {
        requestServiceBtn.addEventListener('click', function() {
            // Pre-fill the service request form with scan results
            prefillServiceRequestForm();
            
            // Close scan modal and open request modal
            $('#aiScanModal').modal('hide');
            $('#requestServiceModal').modal('show');
        });
    }
    
    // Start camera on modal open
    $('#aiScanModal').on('shown.bs.modal', function() {
        startCamera();
    });
    
    // Stop camera on modal close
    $('#aiScanModal').on('hidden.bs.modal', function() {
        stopCamera();
    });
    
    function startCamera() {
        if (navigator.mediaDevices && navigator.mediaDevices.getUserMedia) {
            navigator.mediaDevices.getUserMedia({
                video: { facingMode: facingMode }
            }).then(function(stream) {
                video.srcObject = stream;
                video.play();
            }).catch(function(error) {
                console.error("Error accessing camera:", error);
                simulateCameraIfNeeded();
            });
        } else {
            console.warn("getUserMedia not supported");
            simulateCameraIfNeeded();
        }
    }
    
    function simulateCameraIfNeeded() {
        // Display a placeholder or static image in simulation mode
        console.log("Using simulated camera feed");
        
        // Show a placeholder image instead of live feed
        video.style.display = 'none';
        
        // Create a placeholder image
        const placeholderImg = document.createElement('img');
        placeholderImg.src = '/images/vehicle-placeholder.jpg';
        placeholderImg.className = 'simulated-camera-feed';
        placeholderImg.style.width = '100%';
        placeholderImg.style.height = 'auto';
        
        video.parentNode.insertBefore(placeholderImg, video);
    }
    
    function stopCamera() {
        if (video.srcObject) {
            const tracks = video.srcObject.getTracks();
            tracks.forEach(track => track.stop());
            video.srcObject = null;
        }
        
        // Remove any simulation placeholders
        const placeholders = document.querySelectorAll('.simulated-camera-feed');
        placeholders.forEach(el => el.remove());
        
        // Reset video display
        video.style.display = 'block';
    }
    
    function captureImage() {
        // Show loading overlay
        document.querySelector('.loading-overlay').classList.remove('hidden');
        
        setTimeout(function() {
            // In simulation mode, use predefined results
            processSimulatedScanResults();
        }, 2000); // Simulate processing time
    }
    
    function processSimulatedScanResults() {
        // Get references to result elements
        const resultsSection = document.querySelector('.scan-results');
        const loadingOverlay = document.querySelector('.loading-overlay');
        const issuesList = document.getElementById('issues-list');
        const recommendedAction = document.getElementById('recommended-action');
        const capturedImage = document.getElementById('captured-image');
        const resultsFooter = document.querySelector('.scan-results-footer');
        
        // Set captured image to a placeholder
        capturedImage.src = '/images/vehicle-scan-result.jpg';
        
        // Clear previous issues
        issuesList.innerHTML = '';
        
        // Add simulated issues
        const issues = [
            { type: 'Minor', location: 'Front Bumper', description: 'Scratch' },
            { type: 'Moderate', location: 'Rear Right Tire', description: 'Low pressure' },
            { type: 'Information', location: 'Oil Level', description: 'Due for change' }
        ];
        
        issues.forEach(issue => {
            const li = document.createElement('li');
            li.className = `issue-item ${issue.type.toLowerCase()}`;
            li.innerHTML = `<span class="issue-type">${issue.type}</span>: 
                <strong>${issue.location}</strong> - ${issue.description}`;
            issuesList.appendChild(li);
        });
        
        // Set recommendation
        recommendedAction.textContent = 'The issues detected are minor. We recommend scheduling a service appointment at your convenience.';
        
        // Hide loading, show results
        loadingOverlay.classList.add('hidden');
        resultsSection.classList.remove('hidden');
        resultsFooter.classList.remove('hidden');
        
        // Hide scan controls and instructions
        document.querySelector('.scan-controls').classList.add('hidden');
        document.querySelector('.scan-instructions').classList.add('hidden');
        document.querySelector('.video-container').classList.add('hidden');
    }
    
    function resetScan() {
        // Hide results, show scan UI
        document.querySelector('.scan-results').classList.add('hidden');
        document.querySelector('.scan-results-footer').classList.add('hidden');
        document.querySelector('.scan-controls').classList.remove('hidden');
        document.querySelector('.scan-instructions').classList.remove('hidden');
        document.querySelector('.video-container').classList.remove('hidden');
        
        // Restart camera
        startCamera();
    }
    
    function prefillServiceRequestForm() {
        // Get the service request form
        const serviceTypeSelect = document.getElementById('service-type');
        const issueDescriptionTextarea = document.getElementById('issue-description');
        
        // Prefill with scan results
        if (serviceTypeSelect) serviceTypeSelect.value = 'mechanic';
        if (issueDescriptionTextarea) {
            issueDescriptionTextarea.value = 'Issues detected by AI scan: 1) Front bumper scratch 2) Low tire pressure in rear right tire 3) Oil change needed';
        }
    }
}

// Setup UI event listeners
function setupEventListeners() {
    // Mobile menu toggle
    const mobileToggle = document.querySelector('.mobile-toggle');
    if (mobileToggle) {
        mobileToggle.addEventListener('click', function() {
            document.querySelector('.sidebar').classList.toggle('active');
        });
    }
    
    // Navigation tab switching
    const navLinks = document.querySelectorAll('.sidebar-nav a[data-tab]');
    navLinks.forEach(link => {
        link.addEventListener('click', function(e) {
            e.preventDefault();
            const tabName = this.getAttribute('data-tab');
            // Handle tab switching logic here
            console.log(`Switching to tab: ${tabName}`);
            
            // Update active state
            document.querySelector('.sidebar-nav li.active').classList.remove('active');
            this.closest('li').classList.add('active');
        });
    });
    
    // Service request form submission
    const submitRequestBtn = document.getElementById('submit-service-request');
    if (submitRequestBtn) {
        submitRequestBtn.addEventListener('click', function() {
            const form = document.getElementById('service-request-form');
            if (form.checkValidity()) {
                // Get form data
                const serviceType = document.getElementById('service-type').value;
                const issueDescription = document.getElementById('issue-description').value;
                const location = document.getElementById('location-input').value;
                const vehicleDetails = document.getElementById('vehicle-details').value;
                const useCurrentLocation = document.getElementById('use-current-location').checked;
                
                // Send request
                submitServiceRequest({
                    serviceType,
                    issueDescription,
                    location: useCurrentLocation ? 'current' : location,
                    vehicleDetails
                });
                
                // Close modal
                $('#requestServiceModal').modal('hide');
                
                // Show success toast
                showToast('Service request submitted successfully!', 'success');
            } else {
                form.reportValidity();
            }
        });
    }
    
    // Provider details modal
    document.addEventListener('click', function(e) {
        if (e.target && e.target.classList.contains('view-provider-details')) {
            e.preventDefault();
            const providerId = e.target.getAttribute('data-provider-id');
            if (providerId) {
                loadProviderDetails(providerId);
            }
        }
    });
    
    // Request details modal
    document.addEventListener('click', function(e) {
        if (e.target && e.target.classList.contains('view-request-details')) {
            e.preventDefault();
            const requestId = e.target.getAttribute('data-request-id');
            if (requestId) {
                loadRequestDetails(requestId);
            }
        }
    });
    
    // Cancel request button
    const cancelRequestBtn = document.getElementById('cancel-request');
    if (cancelRequestBtn) {
        cancelRequestBtn.addEventListener('click', function() {
            const requestId = this.getAttribute('data-request-id');
            if (requestId) {
                cancelRequest(requestId);
            }
        });
    }
    
    // Review service button
    const reviewServiceBtn = document.getElementById('review-service');
    if (reviewServiceBtn) {
        reviewServiceBtn.addEventListener('click', function() {
            const requestId = this.getAttribute('data-request-id');
            if (requestId) {
                // Show review form (implement as needed)
                console.log(`Show review form for request ${requestId}`);
            }
        });
    }
    
    // Service request button
    const requestServiceBtn = document.querySelector('.action-button.request-service');
    if (requestServiceBtn) {
        requestServiceBtn.addEventListener('click', function() {
            $('#requestServiceModal').modal('show');
        });
    }
    
    // AI scan button
    const aiScanBtn = document.querySelector('.action-button.ai-scan-button');
    if (aiScanBtn) {
        aiScanBtn.addEventListener('click', function() {
            $('#aiScanModal').modal('show');
        });
    }
}

// Initialize map
function initMap() {
    // Check if map container exists
    const mapContainer = document.getElementById('service-map');
    if (!mapContainer) return;
    
    // Create map (using Google Maps or alternative)
    const map = new google.maps.Map(mapContainer, {
        center: { lat: 37.7749, lng: -122.4194 }, // Default to San Francisco
        zoom: 12
    });
    
    // Try to get user's current location
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(function(position) {
            const userLocation = {
                lat: position.coords.latitude,
                lng: position.coords.longitude
            };
            
            // Center map on user location
            map.setCenter(userLocation);
            
            // Add user marker
            new google.maps.Marker({
                position: userLocation,
                map: map,
                icon: '/images/user-marker.png',
                title: 'Your Location'
            });
            
            // Load nearby services
            loadNearbyServices(position.coords.latitude, position.coords.longitude, map);
        }, function() {
            // Handle geolocation error
            console.warn("Geolocation permission denied");
            
            // Load services with default location
            loadNearbyServices(37.7749, -122.4194, map);
        });
    } else {
        console.warn("Geolocation not supported");
        
        // Load services with default location
        loadNearbyServices(37.7749, -122.4194, map);
    }
}

// Load nearby services
function loadNearbyServices(latitude, longitude, map) {
    // In a real app, this would fetch from an API
    
    // Simulate API call in simulation mode
    setTimeout(function() {
        // Sample data for nearby mechanics
        const mechanics = [
            { id: 1, name: "John Smith Auto Repairs", latitude: latitude + 0.01, longitude: longitude - 0.005, rating: 4.8 },
            { id: 2, name: "Jane's Auto Shop", latitude: latitude - 0.008, longitude: longitude + 0.01, rating: 4.5 }
        ];
        
        // Sample data for nearby towing services
        const towingServices = [
            { id: 3, name: "Express Towing", latitude: latitude + 0.015, longitude: longitude + 0.008, rating: 4.7 }
        ];
        
        // Add mechanics to map
        mechanics.forEach(mechanic => {
            const marker = new google.maps.Marker({
                position: { lat: mechanic.latitude, lng: mechanic.longitude },
                map: map,
                icon: '/images/mechanic-marker.png',
                title: mechanic.name
            });
            
            // Add click event to marker
            const infoWindow = new google.maps.InfoWindow({
                content: `
                    <div class="map-info-window">
                        <h5>${mechanic.name}</h5>
                        <p>Rating: ${mechanic.rating}/5</p>
                        <a href="#" class="view-provider-details" data-provider-id="${mechanic.id}">View Details</a>
                    </div>
                `
            });
            
            marker.addListener('click', function() {
                infoWindow.open(map, marker);
            });
        });
        
        // Add towing services to map
        towingServices.forEach(service => {
            const marker = new google.maps.Marker({
                position: { lat: service.latitude, lng: service.longitude },
                map: map,
                icon: '/images/towing-marker.png',
                title: service.name
            });
            
            // Add click event to marker
            const infoWindow = new google.maps.InfoWindow({
                content: `
                    <div class="map-info-window">
                        <h5>${service.name}</h5>
                        <p>Rating: ${service.rating}/5</p>
                        <a href="#" class="view-provider-details" data-provider-id="${service.id}">View Details</a>
                    </div>
                `
            });
            
            marker.addListener('click', function() {
                infoWindow.open(map, marker);
            });
        });
    }, 500); // Simulate API delay
}

// Load active requests
function loadActiveRequests() {
    const requestList = document.getElementById('active-request-list');
    if (!requestList) return;
    
    // Simulate API call
    setTimeout(function() {
        // Sample active requests data
        const activeRequests = [
            {
                id: 1,
                type: "Repair",
                issue: "Engine Issues",
                date: new Date(new Date().getTime() - 2 * 60 * 60 * 1000), // 2 hours ago
                status: "In Progress",
                providerName: "John Smith Auto Repairs"
            }
        ];
        
        // Clear existing content
        requestList.innerHTML = '';
        
        if (activeRequests.length === 0) {
            // Show empty state
            const emptyState = document.querySelector('.empty-state');
            if (emptyState) {
                emptyState.classList.remove('hidden');
            }
        } else {
            // Hide empty state
            const emptyState = document.querySelector('.empty-state');
            if (emptyState) {
                emptyState.classList.add('hidden');
            }
            
            // Add requests to list
            activeRequests.forEach(request => {
                const requestEl = document.createElement('div');
                requestEl.className = 'request-card';
                requestEl.innerHTML = `
                    <div class="request-header">
                        <span class="request-type">${request.type}</span>
                        <span class="request-status ${request.status.toLowerCase().replace(' ', '-')}">${request.status}</span>
                    </div>
                    <div class="request-body">
                        <p class="request-issue">${request.issue}</p>
                        <p class="request-provider">${request.providerName}</p>
                        <p class="request-time">${formatTimeAgo(request.date)}</p>
                    </div>
                    <div class="request-actions">
                        <a href="#" class="view-request-details" data-request-id="${request.id}">View Details</a>
                    </div>
                `;
                requestList.appendChild(requestEl);
            });
        }
    }, 500); // Simulate API delay
}

// Load provider details
function loadProviderDetails(providerId) {
    const detailsContainer = document.querySelector('.provider-details-content');
    if (!detailsContainer) return;
    
    // Show loading state
    detailsContainer.innerHTML = '<div class="loading">Loading...</div>';
    
    // Open modal
    $('#providerDetailsModal').modal('show');
    
    // Simulate API call
    setTimeout(function() {
        // Sample provider details
        const providerDetails = {
            id: providerId,
            name: providerId == 1 ? "John Smith Auto Repairs" : (providerId == 2 ? "Jane's Auto Shop" : "Express Towing"),
            type: providerId == 3 ? "towing" : "mechanic",
            rating: providerId == 1 ? 4.8 : (providerId == 2 ? 4.5 : 4.7),
            specialization: providerId == 1 ? "Engine Repairs" : (providerId == 2 ? "Electrical Systems" : null),
            responseTime: providerId == 3 ? "15-20 min" : null,
            available: true,
            phone: providerId == 1 ? "555-123-4567" : (providerId == 2 ? "555-987-6543" : "555-789-0123"),
            distance: providerId == 1 ? 2.3 : (providerId == 2 ? 3.1 : 4.2),
            address: "123 Main St, Anytown, USA",
            hours: "Mon-Fri: 8am-6pm, Sat: 9am-5pm, Sun: Closed"
        };
        
        // Update content
        detailsContainer.innerHTML = `
            <div class="provider-card">
                <div class="provider-header">
                    <h4>${providerDetails.name}</h4>
                    <div class="provider-rating">
                        ${getRatingStars(providerDetails.rating)}
                        <span>${providerDetails.rating.toFixed(1)}</span>
                    </div>
                </div>
                <div class="provider-details">
                    <div class="detail-item">
                        <i class="fas fa-tag"></i>
                        <span>${providerDetails.type === 'mechanic' ? 'Mechanic' : 'Towing Service'}</span>
                    </div>
                    ${providerDetails.specialization ? `
                    <div class="detail-item">
                        <i class="fas fa-tools"></i>
                        <span>Specializes in ${providerDetails.specialization}</span>
                    </div>
                    ` : ''}
                    ${providerDetails.responseTime ? `
                    <div class="detail-item">
                        <i class="fas fa-clock"></i>
                        <span>Response Time: ${providerDetails.responseTime}</span>
                    </div>
                    ` : ''}
                    <div class="detail-item">
                        <i class="fas fa-map-marker-alt"></i>
                        <span>${providerDetails.distance.toFixed(1)} miles away</span>
                    </div>
                    <div class="detail-item">
                        <i class="fas fa-phone"></i>
                        <span>${providerDetails.phone}</span>
                    </div>
                    <div class="detail-item">
                        <i class="fas fa-home"></i>
                        <span>${providerDetails.address}</span>
                    </div>
                    <div class="detail-item">
                        <i class="fas fa-clock"></i>
                        <span>${providerDetails.hours}</span>
                    </div>
                </div>
                <div class="provider-availability">
                    <span class="${providerDetails.available ? 'available' : 'unavailable'}">
                        ${providerDetails.available ? 'Available Now' : 'Currently Unavailable'}
                    </span>
                </div>
            </div>
        `;
        
        // Update request button
        const requestBtn = document.getElementById('request-specific-provider');
        if (requestBtn) {
            requestBtn.setAttribute('data-provider-id', providerId);
            // Update button state based on availability
            requestBtn.disabled = !providerDetails.available;
        }
    }, 500); // Simulate API delay
}

// Load request details
function loadRequestDetails(requestId) {
    const detailsContainer = document.querySelector('.request-details-content');
    if (!detailsContainer) return;
    
    // Show loading state
    detailsContainer.innerHTML = '<div class="loading">Loading...</div>';
    
    // Open modal
    $('#requestDetailsModal').modal('show');
    
    // Simulate API call
    setTimeout(function() {
        // Sample request details
        const requestDetails = {
            id: requestId,
            type: requestId == 3 ? "Towing" : "Repair",
            issue: requestId == 3 ? "Emergency Towing" : (requestId == 2 ? "Flat Tire" : "Engine Issues"),
            date: requestId == 3 ? new Date(new Date().getTime() - 48 * 60 * 60 * 1000) : (requestId == 2 ? new Date() : new Date(new Date().getTime() - 24 * 60 * 60 * 1000)),
            status: requestId == 3 ? "Completed" : (requestId == 2 ? "Pending" : "In Progress"),
            providerName: requestId == 3 ? "Express Towing" : (requestId == 1 ? "John Smith Auto Repairs" : ""),
            providerId: requestId == 3 ? 3 : (requestId == 1 ? 1 : null),
            location: "123 Main St, Anytown, USA",
            vehicle: "2018 Toyota Corolla",
            notes: requestId == 3 ? "Vehicle was towed to shop" : (requestId == 2 ? "Waiting for service provider" : "Mechanic working on engine diagnosis"),
            estimatedTime: requestId == 1 ? "2 hours" : (requestId == 2 ? "20-30 minutes" : null)
        };
        
        // Update content
        detailsContainer.innerHTML = `
            <div class="request-detail-card">
                <div class="request-status-header ${requestDetails.status.toLowerCase().replace(' ', '-')}">
                    <h4>Status: ${requestDetails.status}</h4>
                </div>
                <div class="request-info">
                    <div class="info-item">
                        <span class="info-label">Request Type:</span>
                        <span class="info-value">${requestDetails.type}</span>
                    </div>
                    <div class="info-item">
                        <span class="info-label">Issue:</span>
                        <span class="info-value">${requestDetails.issue}</span>
                    </div>
                    <div class="info-item">
                        <span class="info-label">Date/Time:</span>
                        <span class="info-value">${requestDetails.date.toLocaleString()}</span>
                    </div>
                    <div class="info-item">
                        <span class="info-label">Service Provider:</span>
                        <span class="info-value">
                            ${requestDetails.providerName || 'Not assigned yet'}
                            ${requestDetails.providerId ? `<a href="#" class="view-provider-details" data-provider-id="${requestDetails.providerId}">(View Details)</a>` : ''}
                        </span>
                    </div>
                    <div class="info-item">
                        <span class="info-label">Location:</span>
                        <span class="info-value">${requestDetails.location}</span>
                    </div>
                    <div class="info-item">
                        <span class="info-label">Vehicle:</span>
                        <span class="info-value">${requestDetails.vehicle}</span>
                    </div>
                    ${requestDetails.estimatedTime ? `
                    <div class="info-item">
                        <span class="info-label">Estimated Time:</span>
                        <span class="info-value">${requestDetails.estimatedTime}</span>
                    </div>
                    ` : ''}
                </div>
                <div class="request-notes">
                    <h5>Notes:</h5>
                    <p>${requestDetails.notes}</p>
                </div>
            </div>
        `;
        
        // Update buttons
        const cancelBtn = document.getElementById('cancel-request');
        const reviewBtn = document.getElementById('review-service');
        
        if (cancelBtn) {
            // Only show cancel button for pending or in progress requests
            if (requestDetails.status === 'Pending' || requestDetails.status === 'In Progress') {
                cancelBtn.classList.remove('hidden');
                cancelBtn.setAttribute('data-request-id', requestId);
            } else {
                cancelBtn.classList.add('hidden');
            }
        }
        
        if (reviewBtn) {
            // Only show review button for completed requests
            if (requestDetails.status === 'Completed') {
                reviewBtn.classList.remove('hidden');
                reviewBtn.setAttribute('data-request-id', requestId);
            } else {
                reviewBtn.classList.add('hidden');
            }
        }
    }, 500); // Simulate API delay
}

// Submit service request
function submitServiceRequest(requestData) {
    // In a real app, this would POST to an API endpoint
    console.log('Submitting service request:', requestData);
    
    // Simulate successful request
    setTimeout(function() {
        // Update active requests list
        loadActiveRequests();
    }, 1000);
}

// ... existing code ...

// Helper function to generate star ratings
function getRatingStars(rating) {
    const fullStars = Math.floor(rating);
    const halfStar = rating % 1 >= 0.5;
    const emptyStars = 5 - fullStars - (halfStar ? 1 : 0);
    
    let starsHtml = '';
    
    // Add full stars
    for (let i = 0; i < fullStars; i++) {
        starsHtml += '<i class="fas fa-star"></i>';
    }
    
    // Add half star if needed
    if (halfStar) {
        starsHtml += '<i class="fas fa-star-half-alt"></i>';
    }
    
    // Add empty stars
    for (let i = 0; i < emptyStars; i++) {
        starsHtml += '<i class="far fa-star"></i>';
    }
    
    return starsHtml;
}

// Show toast notification
function showToast(message, type = 'info') {
    const toastContainer = document.querySelector('.toast-container');
    if (!toastContainer) return;
    
    const toast = document.createElement('div');
    toast.className = `toast ${type}`;
    toast.innerHTML = `
        <div class="toast-content">
            <i class="fas ${type === 'success' ? 'fa-check-circle' : (type === 'error' ? 'fa-exclamation-circle' : 'fa-info-circle')}"></i>
            <span>${message}</span>
        </div>
        <div class="toast-progress"></div>
    `;
    
    toastContainer.appendChild(toast);
    
    // Show toast
    setTimeout(() => {
        toast.classList.add('show');
    }, 10);
    
    // Hide and remove toast after 5 seconds
    setTimeout(() => {
        toast.classList.remove('show');
        setTimeout(() => {
            toast.remove();
        }, 300);
    }, 5000);
} 