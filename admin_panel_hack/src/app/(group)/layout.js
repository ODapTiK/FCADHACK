import Header from "@/components/header/Header";
import ConfigContext from "@/components/ConfigContext";
import SourcesContext from "@/components/SourcesContext";

export default function Layout({ children }) {
  return (
    <ConfigContext>
      <SourcesContext>
        <Header/>
        {children}
      </SourcesContext>
    </ConfigContext>
  );
}