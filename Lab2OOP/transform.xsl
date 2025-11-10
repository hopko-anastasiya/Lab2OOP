<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output method="html" encoding="UTF-8"/>

	<xsl:template match="/">
		<html>
			<head>
				<title>Список Матеріалів</title>
				<style>
					body { font-family: sans-serif; }
					table { border-collapse: collapse; width: 80%; margin: 20px; }
					th, td { border: 1px solid black; padding: 8px; text-align: left; }
					th { background-color: #f2f2f2; }
				</style>
			</head>
			<body>
				<h1>Навчальні Матеріали</h1>
				<table>
					<tr>
						<th>Назва</th>
						<th>Автор</th>
						<th>Факультет</th>
						<th>Тип</th>
						<th>Обсяг (стор.)</th>
					</tr>
					<xsl:apply-templates select="Materials/Material"/>
				</table>
			</body>
		</html>
	</xsl:template>

	<xsl:template match="Material">
		<tr>
			<td>
				<xsl:value-of select="@title"/>
			</td>
			<td>
				<xsl:value-of select="Author/@name"/>
			</td>
			<td>
				<xsl:value-of select="Author/@faculty"/>
			</td>
			<td>
				<xsl:value-of select="@type"/>
			</td>
			<td>
				<xsl:value-of select="Details/@pages"/>
			</td>
		</tr>
	</xsl:template>

</xsl:stylesheet>