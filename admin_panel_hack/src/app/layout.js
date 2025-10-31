import AuthContext from "@/components/AuthContext";
import "./globals.css";

export const metadata = {
  title: "Панель администрирования"
};

export default function RootLayout({ children }) {
  return (
    <html lang="en">
      <body>
        <AuthContext>
          {children}
        </AuthContext>
      </body>
    </html>
  );
}