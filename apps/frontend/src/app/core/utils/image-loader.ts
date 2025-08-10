import { ImageLoaderConfig } from '@angular/common';

export const hybridImageLoader = (config: ImageLoaderConfig) => {
  // If the URL is absolute (starts with http:// or https://), use it as is (e.g., Picsum)
  if (config.src.startsWith('http://') || config.src.startsWith('https://')) {
    return config.src;
  }
  // Otherwise, treat as relative and append to Cloudinary base URL
  return `https://res.cloudinary.com/ismaestro/${config.src}`;
};