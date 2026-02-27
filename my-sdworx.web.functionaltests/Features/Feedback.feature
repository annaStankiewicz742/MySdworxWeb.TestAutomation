Feature: Feedback

A short summary of the feature

@functional @feedback
Scenario:  As a user I have an option to send a feedback
    When Privacy Settings shown I accept it
	When I log in as "<userType>" user without 2FA
	When I handle any modal dialogs
	Then I should be successfully logged in
	When I set "<language>" language
    Then Go to profile picker
	When Select send feedback option
	Then I see Send feedback form
	Then Available elements - send feedback CTA (disabled), list with categories,report a problem: is selected by default, cancel CTA, text field
	When I choose any category
	And Type in the text field
	And Select send feedback CTA
	Then Feedback is sent and modal closed automatically
	And I should see the dashboard
	And Successful toast message is shown

	  Examples:
        | userType  | language |
        | TestUser5 | English  |