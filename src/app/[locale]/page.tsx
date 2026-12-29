import Image from "next/image";
import { useTranslations } from "next-intl";
import { Link } from "@/i18n/navigation";
import { Header } from "@/components/layout/header";
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";

export default function HomePage() {
  const t = useTranslations("app");
  const tNav = useTranslations("nav");
  const tCommon = useTranslations("common");

  return (
    <div className="flex min-h-screen flex-col">
      <Header />
      <main id="main-content" className="container mx-auto flex-1 px-4 py-12">
        <section className="mb-10 flex flex-col items-center gap-6 text-center">
          <Image src="/img2.webp" alt="Legal AI" width={120} height={120} className="rounded-full" />
          <h1 className="text-3xl font-bold tracking-tight sm:text-4xl">{t("name")}</h1>
          <p className="mt-3 text-muted-foreground">{t("tagline")}</p>
          <Image src="/img1.png" alt="App icon" width={64} height={64} />
        </section>

        <section className="grid gap-6 md:grid-cols-3">
          <Card>
            <CardHeader>
              <Image src="/img3.jpg" alt="Lawyer workspace" width={320} height={180} className="rounded-md" />
              <CardTitle className="mt-2">{tNav("dashboard")}</CardTitle>
              <CardDescription>Lawyer workspace</CardDescription>
            </CardHeader>
            <CardContent>
              <p className="text-sm text-muted-foreground">
                Professional tools for verified lawyers: cases, documents, research, drafting.
              </p>
              <Button asChild className="mt-4" variant="outline">
                <Link href="/lawyer">Open workspace</Link>
              </Button>
            </CardContent>
          </Card>

          <Card>
            <CardHeader>
              <Image src="/img4.jpg" alt="Public legal info" width={320} height={180} className="rounded-md" />
              <CardTitle className="mt-2">{tNav("publicChat")}</CardTitle>
              <CardDescription>Public module</CardDescription>
            </CardHeader>
            <CardContent>
              <p className="text-sm text-muted-foreground">
                General legal information in plain language, with sources.
              </p>
              <Button asChild className="mt-4" variant="outline">
                <Link href="/public-chat">Ask a question</Link>
              </Button>
            </CardContent>
          </Card>

          <Card>
            <CardHeader>
              <Image src="/img5.png" alt="Administration" width={320} height={180} className="rounded-md" />
              <CardTitle className="mt-2">{tNav("admin")}</CardTitle>
              <CardDescription>Administration (web only)</CardDescription>
            </CardHeader>
            <CardContent>
              <p className="text-sm text-muted-foreground">
                Users, verification, library, settings and audit.
              </p>
              <Button asChild className="mt-4" variant="outline">
                <Link href="/admin">Open admin</Link>
              </Button>
            </CardContent>
          </Card>
        </section>

        <div className="mt-12 flex justify-center">
          <Image src="/chatgpt-image.jpg" alt="Concept" width={400} height={267} className="rounded-lg" />
        </div>

        <p className="mt-12 text-center text-xs text-muted-foreground">{tCommon("disclaimer")}</p>
      </main>
    </div>
  );
}