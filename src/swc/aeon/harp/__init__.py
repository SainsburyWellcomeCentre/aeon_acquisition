"""Configuration models for the Harp devices used by the acquisition packages.

The module declares no namespace, so these classes generate no types of their own and their
fields are generated in each device model deriving from them.
"""

from typing import ClassVar

from bonsai.sgen import SchemaModel
from harp.whoami import WhoAmI
from pydantic import Field


class HarpDevice(SchemaModel):
    """A base class for creating Harp device models."""

    who_am_i: ClassVar[WhoAmI]
    """The unique identifier for the device type."""

    port_name: str = Field(examples=["COM"], description="The name of the device serial port.")


class InputExpander(HarpDevice):
    """Represents a Harp Input Expander device."""

    who_am_i: ClassVar[WhoAmI] = WhoAmI.InputExpander


class OutputExpander(HarpDevice):
    """Represents a Harp Output Expander device."""

    who_am_i: ClassVar[WhoAmI] = WhoAmI.OutputExpander


class ClockSynchronizer(HarpDevice):
    """Represents a Harp Clock Synchronizer device."""

    who_am_i: ClassVar[WhoAmI] = WhoAmI.ClockSynchronizer


class TimestampGeneratorGen3(HarpDevice):
    """Represents a Harp Timestamp Generator Gen3 device."""

    who_am_i: ClassVar[WhoAmI] = WhoAmI.TimestampGeneratorGen3


class CameraController(HarpDevice):
    """Represents a Harp Camera Controller device."""

    who_am_i: ClassVar[WhoAmI] = WhoAmI.CameraController


class CameraControllerGen2(HarpDevice):
    """Represents a Harp Camera Controller Gen2 device."""

    who_am_i: ClassVar[WhoAmI] = WhoAmI.CameraControllerGen2


class Behavior(HarpDevice):
    """Represents a Harp Behavior device."""

    who_am_i: ClassVar[WhoAmI] = WhoAmI.Behavior


class AudioSwitch(HarpDevice):
    """Represents a Harp Audio Switch device."""

    who_am_i: ClassVar[WhoAmI] = WhoAmI.AudioSwitch


class SoundCard(HarpDevice):
    """Represents a Harp Sound Card device."""

    who_am_i: ClassVar[WhoAmI] = WhoAmI.SoundCard


class RfidReader(HarpDevice):
    """Represents a Harp RFID Reader device."""

    who_am_i: ClassVar[WhoAmI] = WhoAmI.RfidReader
