import {
  Alert,
  Dialog,
  DialogActions,
  DialogContent,
  DialogContentText,
  DialogTitle,
  Button,
  Snackbar,
  Stack,
} from "@mui/material";
import { useMemo, useState } from "react";

import { downloadFile } from "../features/files/api/filesApi";
import { FilesTable } from "../features/files/components/FilesTable";
import { UploadSection } from "../features/files/components/UploadSection";
import { useDeleteFile } from "../features/files/hooks/useDeleteFile";
import { useFiles } from "../features/files/hooks/useFiles";
import { useUploadFile } from "../features/files/hooks/useUploadFile";
import { getErrorMessage } from "../shared/lib/error";
import { PageLayout } from "../shared/ui/PageLayout";

type ToastSeverity = "success" | "error";

interface ToastState {
  message: string;
  severity: ToastSeverity;
}

const saveBlobToDisk = (blob: Blob, fileName: string) => {
  const url = URL.createObjectURL(blob);
  const anchor = document.createElement("a");
  anchor.href = url;
  anchor.download = fileName;
  anchor.click();
  URL.revokeObjectURL(url);
};

const App = () => {
  const [toast, setToast] = useState<ToastState | null>(null);
  const [pendingDeleteFileName, setPendingDeleteFileName] = useState<string | null>(null);

  const filesQuery = useFiles();
  const uploadFileMutation = useUploadFile();
  const deleteFileMutation = useDeleteFile();

  const filesError = filesQuery.isError ? getErrorMessage(filesQuery.error, "Failed to load files.") : undefined;

  const files = useMemo(() => filesQuery.data ?? [], [filesQuery.data]);

  const showError = (message: string) => {
    setToast({ message, severity: "error" });
  };

  const showSuccess = (message: string) => {
    setToast({ message, severity: "success" });
  };

  const handleUpload = async (file: File) => {
    try {
      await uploadFileMutation.mutateAsync(file);
    } catch (error) {
      showError(getErrorMessage(error, "Upload failed."));
      throw error;
    }
  };

  const handleDownload = async (fileName: string) => {
    try {
      const downloaded = await downloadFile(fileName);
      saveBlobToDisk(downloaded.blob, downloaded.fileName);
      showSuccess(`Downloaded ${downloaded.fileName}.`);
    } catch (error) {
      showError(getErrorMessage(error, "Download failed."));
    }
  };

  const confirmDelete = async () => {
    if (!pendingDeleteFileName) {
      return;
    }

    try {
      await deleteFileMutation.mutateAsync(pendingDeleteFileName);
      showSuccess(`Deleted ${pendingDeleteFileName}.`);
    } catch (error) {
      showError(getErrorMessage(error, "Delete failed."));
    } finally {
      setPendingDeleteFileName(null);
    }
  };

  return (
    <PageLayout>
      <Stack spacing={2.5}>
        <UploadSection
          isUploading={uploadFileMutation.isPending}
          onError={showError}
          onSuccess={showSuccess}
          onUpload={handleUpload}
        />

        <FilesTable
          files={files}
          isLoading={filesQuery.isLoading}
          errorMessage={filesError}
          pendingDeleteFileName={deleteFileMutation.isPending ? pendingDeleteFileName ?? undefined : undefined}
          onDelete={(fileName) => setPendingDeleteFileName(fileName)}
          onDownload={handleDownload}
        />
      </Stack>

      <Dialog
        open={Boolean(pendingDeleteFileName)}
        onClose={() => {
          if (!deleteFileMutation.isPending) {
            setPendingDeleteFileName(null);
          }
        }}
      >
        <DialogTitle>Delete file?</DialogTitle>
        <DialogContent>
          <DialogContentText>
            This action cannot be undone. "{pendingDeleteFileName}" will be removed permanently.
          </DialogContentText>
        </DialogContent>
        <DialogActions>
          <Button disabled={deleteFileMutation.isPending} onClick={() => setPendingDeleteFileName(null)}>
            Cancel
          </Button>
          <Button color="error" variant="contained" disabled={deleteFileMutation.isPending} onClick={() => void confirmDelete()}>
            Delete
          </Button>
        </DialogActions>
      </Dialog>

      {toast ? (
        <Snackbar
          open
          autoHideDuration={3500}
          onClose={() => setToast(null)}
          anchorOrigin={{ vertical: "bottom", horizontal: "right" }}
        >
          <Alert elevation={6} variant="filled" severity={toast.severity} onClose={() => setToast(null)}>
            {toast.message}
          </Alert>
        </Snackbar>
      ) : null}
    </PageLayout>
  );
};

export default App;
