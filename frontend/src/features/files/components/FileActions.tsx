import DeleteOutlineIcon from "@mui/icons-material/DeleteOutline";
import DownloadOutlinedIcon from "@mui/icons-material/DownloadOutlined";
import { CircularProgress, IconButton, Stack, Tooltip } from "@mui/material";

interface FileActionsProps {
  fileName: string;
  isDeleting: boolean;
  isDownloading: boolean;
  onDelete: () => void;
  onDownload: () => void;
}

export const FileActions = ({
  fileName,
  isDeleting,
  isDownloading,
  onDelete,
  onDownload,
}: FileActionsProps) => (
  <Stack direction="row" spacing={0.5} justifyContent="flex-end">
    <Tooltip title={`Download ${fileName}`}>
      <span>
        <IconButton
          aria-label={`Download ${fileName}`}
          onClick={onDownload}
          disabled={isDeleting || isDownloading}
          size="small"
          color="primary"
        >
          {isDownloading ? <CircularProgress size={18} /> : <DownloadOutlinedIcon fontSize="small" />}
        </IconButton>
      </span>
    </Tooltip>

    <Tooltip title={`Delete ${fileName}`}>
      <span>
        <IconButton
          aria-label={`Delete ${fileName}`}
          onClick={onDelete}
          disabled={isDeleting || isDownloading}
          size="small"
          color="error"
        >
          {isDeleting ? <CircularProgress size={18} color="error" /> : <DeleteOutlineIcon fontSize="small" />}
        </IconButton>
      </span>
    </Tooltip>
  </Stack>
);
