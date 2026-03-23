import UploadFileOutlinedIcon from "@mui/icons-material/UploadFileOutlined";
import { Box, Button, CircularProgress, Paper, Stack, Typography } from "@mui/material";
import { useRef, useState } from "react";

interface UploadSectionProps {
  isUploading: boolean;
  onError: (message: string) => void;
  onSuccess: (message: string) => void;
  onUpload: (file: File) => Promise<void>;
}

export const UploadSection = ({ isUploading, onError, onSuccess, onUpload }: UploadSectionProps) => {
  const [selectedFile, setSelectedFile] = useState<File | null>(null);
  const inputRef = useRef<HTMLInputElement | null>(null);

  const handleUpload = async () => {
    if (!selectedFile) {
      onError("Please select a file first.");
      return;
    }

    await onUpload(selectedFile);
    onSuccess(`Uploaded ${selectedFile.name}.`);
    setSelectedFile(null);

    if (inputRef.current) {
      inputRef.current.value = "";
    }
  };

  return (
    <Paper sx={{ p: { xs: 2, md: 3 }, borderRadius: 3 }} elevation={0} variant="outlined">
      <Stack direction={{ xs: "column", sm: "row" }} spacing={2} alignItems={{ xs: "stretch", sm: "center" }}>
        <Box sx={{ flex: 1 }}>
          <Typography variant="subtitle1" fontWeight={600}>
            Upload a file
          </Typography>
          <Typography variant="body2" color="text.secondary" sx={{ mb: 1 }}>
            Any file type is accepted.
          </Typography>
          <input
            ref={inputRef}
            aria-label="Select file to upload"
            type="file"
            onChange={(event) => setSelectedFile(event.target.files?.[0] ?? null)}
            disabled={isUploading}
          />
        </Box>

        <Button
          variant="contained"
          onClick={() => void handleUpload()}
          startIcon={isUploading ? <CircularProgress color="inherit" size={18} /> : <UploadFileOutlinedIcon />}
          disabled={isUploading}
          sx={{ minWidth: { sm: 170 } }}
        >
          {isUploading ? "Uploading..." : "Upload"}
        </Button>
      </Stack>
    </Paper>
  );
};
