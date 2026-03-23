import FolderOpenRoundedIcon from "@mui/icons-material/FolderOpenRounded";
import { Box, Container, Stack, Typography } from "@mui/material";
import type { PropsWithChildren } from "react";

export const PageLayout = ({ children }: PropsWithChildren) => (
  <Box
    sx={{
      minHeight: "100dvh",
      py: { xs: 4, md: 8 },
      background:
        "radial-gradient(circle at 10% 0%, rgba(45, 111, 134, 0.16), transparent 40%), radial-gradient(circle at 90% 5%, rgba(214, 116, 72, 0.15), transparent 36%), linear-gradient(180deg, #f6fbfd 0%, #ffffff 38%)",
    }}
  >
    <Container maxWidth="lg">
      <Stack spacing={3}>
        <Stack direction={{ xs: "column", sm: "row" }} spacing={1.5} alignItems={{ sm: "center" }}>
          <Box
            sx={{
              width: 44,
              height: 44,
              borderRadius: 2,
              bgcolor: "#0f6178",
              color: "white",
              display: "grid",
              placeItems: "center",
              flexShrink: 0,
            }}
          >
            <FolderOpenRoundedIcon fontSize="small" />
          </Box>

          <Box>
            <Typography variant="h4" component="h1" sx={{ letterSpacing: "-0.02em" }}>
              File Management
            </Typography>
            <Typography variant="body1" color="text.secondary">
              Upload, browse, download, and delete files in one place.
            </Typography>
          </Box>
        </Stack>

        {children}
      </Stack>
    </Container>
  </Box>
);
