<Window x:Class="TravelAgency.App.Views.Client.BookOfferDialog"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Book Offer"
        Width="420"
        Height="340"
        WindowStartupLocation="CenterOwner"
        ResizeMode="NoResize"
        Background="{StaticResource AppBackgroundBrush}">

    <Grid Margin="20">
        <Border Style="{StaticResource CardBorderStyle}">
            <StackPanel>
                <TextBlock Text="{Binding Offer.Title}" Style="{StaticResource SectionTitleStyle}" Margin="0,0,0,4" />
                <TextBlock Text="{Binding Offer.Destination}" Style="{StaticResource MutedTextStyle}" Margin="0,0,0,14" />

                <TextBlock Text="Number of people" Style="{StaticResource MutedTextStyle}" Margin="0,0,0,4" />
                <TextBox Text="{Binding NbPeople, UpdateSourceTrigger=PropertyChanged}"
                         Style="{StaticResource InputTextBoxStyle}"
                         Margin="0,0,0,12" />

                <TextBlock FontSize="14" FontWeight="SemiBold" Foreground="{StaticResource PrimaryBrush}" Margin="0,0,0,8">
                    <Run Text="Estimated Total: " />
                    <Run Text="{Binding EstimatedTotal, Mode=OneWay, StringFormat='{}{0:N0} XAF'}" />
                </TextBlock>

                <TextBlock Text="{Binding ErrorMessage}"
                           Foreground="{StaticResource DangerBrush}"
                           FontSize="12"
                           TextWrapping="Wrap"
                           Margin="0,0,0,12" />

                <StackPanel Orientation="Horizontal" HorizontalAlignment="Right" Margin="0,8,0,0">
                    <Button Content="Cancel"
                            Click="Cancel_Click"
                            Style="{StaticResource SecondaryButtonStyle}"
                            Margin="0,0,10,0" />
                    <Button Content="Send Request"
                            Click="Confirm_Click"
                            Style="{StaticResource PrimaryButtonStyle}" />
                </StackPanel>
            </StackPanel>
        </Border>
    </Grid>
</Window>