import { useState, useEffect } from 'react';
import './Toast.css';

let toastId = 0;
let toastContainer = null;

export const showToast = (message, type = 'info') => {
  if (!toastContainer) {
    toastContainer = document.createElement('div');
    toastContainer.className = 'toast-container';
    document.body.appendChild(toastContainer);
  }

  const toast = document.createElement('div');
  toast.className = `toast toast-${type}`;
  toast.textContent = message;
  toast.id = `toast-${++toastId}`;
  
  toastContainer.appendChild(toast);
  
  setTimeout(() => {
    if (toast.parentNode) {
      toast.parentNode.removeChild(toast);
    }
  }, 4000);
};

function Toast() {
  return null;
}

export default Toast;