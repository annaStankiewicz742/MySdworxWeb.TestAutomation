Feature: User Profiles Professional
	As a professional persona user
	I want to have access to professional features
	So that I can manage my professional profile effectively

A short summary of the feature

@smoke @profiles @professional
Scenario: Personal Dashboard don't shown for professional persona without personal account
    When Privacy Settings shown I accept it
	When I log in as "<userType>" user
	Then I should be successfully logged in
	And I should see url contains "<url>"
	When I handle any modal dialogs
	Then I see category view
	And I see applications
	And Go to profile picker
	And I should see only professional profile
	And I go to settings
	And I dont see employee tab
	And I dont see profile photo

Examples:
	| userType  | url              | profile type |
	| TestUser3 | /portal/company/ | Professional |
