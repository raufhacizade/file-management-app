import DescriptionOutlinedIcon from "@mui/icons-material/DescriptionOutlined";
import { Box, Stack, Typography } from "@mui/material";

export const EmptyState = () => (
  <Stack
    spacing={1}
    alignItems="center"
    justifyContent="center"
    sx={{
      py: 8,
      px: 2,
      color: "text.secondary",
      textAlign: "center",
    }}
  >
    <Box
      sx={{
        width: 58,
        height: 58,
        borderRadius: "50%",
        display: "grid",
        placeItems: "center",
        bgcolor: "rgba(35, 89, 109, 0.1)",
      }}
    >
      <DescriptionOutlinedIcon fontSize="large" />
    </Box>
    <Typography variant="h6">No files yet</Typography>
    <Typography variant="body2">Upload your first file to get started.</Typography>
  </Stack>
);
