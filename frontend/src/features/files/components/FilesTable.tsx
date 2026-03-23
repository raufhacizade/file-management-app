import {
  Alert,
  Box,
  CircularProgress,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Typography,
} from "@mui/material";
import { useState } from "react";

import type { FileItem } from "../types/file.types";
import { EmptyState } from "./EmptyState";
import { FileActions } from "./FileActions";

interface FilesTableProps {
  errorMessage?: string;
  files: FileItem[];
  isLoading: boolean;
  onDelete: (fileName: string) => void;
  onDownload: (fileName: string) => Promise<void>;
  pendingDeleteFileName?: string;
}

const bytesFormatter = new Intl.NumberFormat("en-US");

const formatSize = (bytes: number): string => {
  if (bytes < 1024) {
    return `${bytesFormatter.format(bytes)} B`;
  }

  const units = ["KB", "MB", "GB", "TB"];
  let value = bytes;
  let unitIndex = -1;

  while (value >= 1024 && unitIndex < units.length - 1) {
    value /= 1024;
    unitIndex += 1;
  }

  return `${value.toFixed(1)} ${units[unitIndex]}`;
};

const formatDate = (value: string): string =>
  new Date(value).toLocaleString(undefined, {
    year: "numeric",
    month: "short",
    day: "2-digit",
    hour: "2-digit",
    minute: "2-digit",
  });

export const FilesTable = ({
  errorMessage,
  files,
  isLoading,
  onDelete,
  onDownload,
  pendingDeleteFileName,
}: FilesTableProps) => {
  const [downloadingFileName, setDownloadingFileName] = useState<string | null>(null);

  const handleDownload = async (fileName: string) => {
    setDownloadingFileName(fileName);
    try {
      await onDownload(fileName);
    } finally {
      setDownloadingFileName(null);
    }
  };

  return (
    <Paper sx={{ borderRadius: 3 }} elevation={0} variant="outlined">
      <Box sx={{ px: { xs: 2, md: 3 }, pt: { xs: 2, md: 3 }, pb: 1 }}>
        <Typography variant="h6" fontWeight={700}>
          Uploaded Files
        </Typography>
      </Box>

      {errorMessage ? (
        <Box sx={{ px: { xs: 2, md: 3 }, pb: 2 }}>
          <Alert severity="error">{errorMessage}</Alert>
        </Box>
      ) : null}

      {isLoading ? (
        <Box sx={{ py: 8, display: "grid", placeItems: "center" }}>
          <CircularProgress />
        </Box>
      ) : files.length === 0 ? (
        <EmptyState />
      ) : (
        <TableContainer>
          <Table size="small" aria-label="Uploaded files table">
            <TableHead>
              <TableRow>
                <TableCell>Name</TableCell>
                <TableCell>Size</TableCell>
                <TableCell>Type</TableCell>
                <TableCell>Uploaded At</TableCell>
                <TableCell align="right">Actions</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {files.map((file) => {
                const isDeleting = pendingDeleteFileName === file.name;
                const isDownloading = downloadingFileName === file.name;

                return (
                  <TableRow key={file.name} hover>
                    <TableCell sx={{ maxWidth: 280, wordBreak: "break-word" }}>{file.name}</TableCell>
                    <TableCell>{formatSize(file.size)}</TableCell>
                    <TableCell>{file.contentType || "unknown"}</TableCell>
                    <TableCell>{formatDate(file.uploadedAt)}</TableCell>
                    <TableCell align="right">
                      <FileActions
                        fileName={file.name}
                        isDeleting={isDeleting}
                        isDownloading={isDownloading}
                        onDelete={() => onDelete(file.name)}
                        onDownload={() => void handleDownload(file.name)}
                      />
                    </TableCell>
                  </TableRow>
                );
              })}
            </TableBody>
          </Table>
        </TableContainer>
      )}
    </Paper>
  );
};
