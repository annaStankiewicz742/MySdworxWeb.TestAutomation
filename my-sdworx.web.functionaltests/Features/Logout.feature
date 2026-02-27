Feature: User Logout
    As a user of the application
    I want to be able to log in with my credentials and 2FA
    So that I can access my account securely

@smoke @logout
Scenario Outline: As a user I get a warning while logging out
    When Privacy Settings shown I accept it
    When I log in as "<userType>" user
    Then I should be successfully logged in
	When I handle any modal dialogs
	And I set "<language>" language
	Then I see "<dashboardMenuName>" in main menu
    #Then I should see the dashboard
    When I log out
	Then I should see a warning message before logging out
    When I click close button warning message closed
    When I log out
	Then I should see a warning message before logging out
    When  I click Cancel button warning message closed

    Examples:
        | userType  | dashboardMenuName | language |
        | TestUser1 | Dashboard         | English  |
