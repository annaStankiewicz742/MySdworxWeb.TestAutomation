Feature: Default Deeplinks Professional

@smoke @deeplinks @professional
Scenario: As a professional persona, I can see my default deeplinks
    When Privacy Settings shown I accept it
    And I log in as "<userType>" user
    When I handle any modal dialogs
    Then I should be successfully logged in
    Then I set language ENG
    #And Go to profile picker
    #And Profesional profile set
    #And I should see the default deeplinks for professional persona

Examples:
	| userType  |
	| TestUser2 |
