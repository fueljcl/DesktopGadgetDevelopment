# Make your first add-on

## Edit the drawing sample

1. Open the DesktopGadget 4.0.0 management window.
2. Open **For creators**. **Start creating** in **Displays** or **Add-ons** also opens this tab.
3. Under **Try a sample**, select **Edit a sample** and change a shape's color or position. Apply your edits to return to the add-on data preview.

You can edit and preview the drawing without signing in or installing the SDK.

## Build Hello and run it locally

1. Install the **Windows x64 SDK** from Microsoft's .NET 10 downloads. Run `dotnet --list-sdks` in a terminal and check for a version starting with `10.0`. The in-app C# compiler also requires this SDK. [Microsoft .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0)
2. Under **Share a ZIP** on the **For creators** tab, open **Sign and export a plugin**. Select the kit's [HelloPlugin.cs](../../samples/hello/HelloPlugin.cs) as your C# source, choose a fresh DLL destination, and select **Compile source to DLL**.
3. Choose `Example.HelloPlugin` as the entry point and select the text Plugin kind. Enter your publisher ID, add-on ID, and version. Follow the prompts to prepare your author signing key.
4. Review the files, sign with your author key, and export to a new ZIP. Save your author public key as well.
5. In **Plugin sandbox**, select the ZIP and your author public key. Review the signature, fingerprint, and contents, then install the add-on.
6. Enter `World` as the installed add-on's input and approve the run. You should see `Hello: World`.

To turn your edited drawing into an add-on, use **Generate source and open signing** in the add-on data preview. Compile the generated C# and sign it in the authoring window. Keep your private author key outside the add-on ZIP.

## Share your signed add-on

Share the add-on ZIP and your author public key. Communicate the key's SHA-256 fingerprint through a separate trusted channel so the recipient can verify it. They can inspect the fingerprint, signature, and contents in **Plugin sandbox** before installing.

## List your work on Marketplace

You can [submit a companion app](connect.md#apply) using your Personal ID in the 4.0.1 website edition. The separate steps below cover listing works on Marketplace.

1. Sign in with your personal ID. If you do not have one yet, create one in the app first.
2. In the management window, open **For creators** and choose **Register as a creator and submit**. Review the registration details and register as a creator.
3. Open **Manage Creator keys**, select your encrypted author key file, and create and verify a backup at another location. Re-enter the password and confirm, then choose **Register or confirm the public key** followed by **Use this key to sign a work**.
4. For the Hello ZIP, select **Plugins** and choose the ZIP and author key. Enter the work details, confirm the rights, and choose **Sign and preview**. Review and confirm the contents, then choose **Submit privately**. Approved add-ons can be listed on Marketplace.

We will announce general availability in our official updates. Paid sales follow a separate process.

[More samples](../../samples/README.md) · [Reference](reference.md) · [Check commands](cli.md) · [Contents](../../README.md)
