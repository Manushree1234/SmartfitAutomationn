Feature: Launch ReSound Smart Fit Application

Scenario: Launch application and create a profile with audiogram points

    Given I launch the ReSound Smart Fit application

    When i click new patient
    And i enter firstname "vip" and lastname "k"

    And i click audiogram

    And i enter audiogram points for left side: 250Hz "20", 1kHz "40", 4kHz "50"
    And i enter audiogram points for right side: 250Hz "20", 1kHz "40", 4kHz "50"

    And i click save

    And I click "New Session"
    And I click "Simulate Session"

    And I click "ReSound Sensia"
    And I select the hearing device "SN962-DRW(RIE)"

    And I click "Both"
    And I click "Simulate"

 # Earmold Configuration
    And for "both" ear i select earpiece "Earmold: 0.6 - 1.2 mm vent"

    And I click "Continue"

    # Side Navigation
    And I click "Gain Adjustments"
    And I click "Fine Tuning"

    # Gain Adjustments
    And I click "1"
    And i click "All"
    And I click "Up Arrow" three times
    And I click "All"

    And i click "2"
    And i click "All"
    And I click "Up Arrow" three times

    # Add Programs
    And I click "Add Program"
    And I click "Music"
    And I click "Outdoor"