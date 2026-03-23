export interface FileItem {
  name: string;
  size: number;
  contentType: string;
  uploadedAt: string;
}

export interface DownloadedFile {
  blob: Blob;
  fileName: string;
}
