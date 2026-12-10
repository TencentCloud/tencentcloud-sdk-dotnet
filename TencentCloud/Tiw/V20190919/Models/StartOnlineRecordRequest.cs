/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Tiw.V20190919.Models
{
    using System.Collections.Generic;

    public class StartOnlineRecordRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 客户的SdkAppId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public long? SdkAppId{ get; set; }

        /// <summary>
        /// 需要录制的白板房间号，取值范围: (1, 4294967295)。
        /// 
        /// 1. 在没有指定`GroupId`的情况下，实时录制默认以`RoomId`的字符串表达形式作为同步白板信令的IM群组ID（比如`RoomId`为12358，则IM群组ID为"12358"），并加群进行信令同步，请在开始录制前确保相应IM群组已创建完成，否则会导致录制失败。
        /// 2. 在没有指定`TRTCRoomId`和`TRTCRoomIdStr`的情况下，默认会以`RoomId`作为TRTC房间号进房拉流进行录制。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomId")]
        public long? RoomId{ get; set; }

        /// <summary>
        /// 用于录制服务进房的用户ID，最大长度不能大于60个字节，格式为`tic_record_user_${RoomId}_${Random}`，其中 `${RoomId} `与录制房间号对应，`${Random}`为一个随机字符串。
        /// 该ID必须是一个单独的未在SDK中使用的ID，录制服务使用这个用户ID进入房间进行音视频与白板录制，若该ID和SDK中使用的ID重复，会导致SDK和录制服务互踢，影响正常录制。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordUserId")]
        public string RecordUserId{ get; set; }

        /// <summary>
        /// 与`RecordUserId`对应的IM签名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordUserSig")]
        public string RecordUserSig{ get; set; }

        /// <summary>
        /// 白板进行信令同步的 IM 群组 ID。
        /// 在没有指定`GroupId`的情况下，实时录制服务将使用 `RoomId` 的字符串形式作为同步白板信令的IM群组ID。
        /// 在指定了`GroupId`的情况下，实时录制将优先使用`GroupId`作为同步白板信令的群组ID。请在开始录制前确保相应的IM群组已创建完成，否则会导致录制失败。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// 录制视频拼接参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Concat")]
        public Concat Concat{ get; set; }

        /// <summary>
        /// 录制白板参数，例如白板宽高等
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Whiteboard")]
        public Whiteboard Whiteboard{ get; set; }

        /// <summary>
        /// 录制混流参数
        /// 特别说明：
        /// 1. 混流功能需要根据额外开通， 请联系腾讯云互动白板客服人员
        /// 2. 使用混流功能，必须提供 Extras 参数，且 Extras 参数中必须包含 "MIX_STREAM"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MixStream")]
        public MixStream MixStream{ get; set; }

        /// <summary>
        /// 使用到的高级功能列表
        /// 可以选值列表：
        /// MIX_STREAM - 混流功能
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Extras")]
        public string[] Extras{ get; set; }

        /// <summary>
        /// 是否需要在结果回调中返回各路流的纯音频录制文件，文件格式为mp3
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioFileNeeded")]
        public bool? AudioFileNeeded{ get; set; }

        /// <summary>
        /// 录制控制参数，用于更精细地指定需要录制哪些流，某一路流是否禁用音频，是否只录制小画面等
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordControl")]
        public RecordControl RecordControl{ get; set; }

        /// <summary>
        /// 录制模式
        /// 
        /// REALTIME_MODE - 实时录制模式（默认）
        /// VIDEO_GENERATION_MODE - 视频生成模式（内测中，需邮件申请开通）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordMode")]
        public string RecordMode{ get; set; }

        /// <summary>
        /// 聊天群组ID，此字段仅适用于`视频生成模式`
        /// 
        /// 在`视频生成模式`下，默认会记录白板群组内的非白板信令消息，如果指定了`ChatGroupId`，则会记录指定群ID的聊天消息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChatGroupId")]
        public string ChatGroupId{ get; set; }

        /// <summary>
        /// 自动停止录制超时时间，单位秒，取值范围[300, 86400], 默认值为300秒。
        /// 
        /// 当超过设定时间房间内没有音视频上行且没有白板操作的时候，录制服务会自动停止当前录制任务。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoStopTimeout")]
        public long? AutoStopTimeout{ get; set; }

        /// <summary>
        /// 内部参数，可忽略
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraData")]
        public string ExtraData{ get; set; }

        /// <summary>
        /// TRTC数字类型房间号，取值范围: (1, 4294967295)。
        /// 
        /// 在同时指定了`RoomId`与`TRTCRoomId`的情况下，优先使用`TRTCRoomId`作为实时录制拉TRTC流的TRTC房间号。
        /// 
        /// 当指定了`TRTCRoomIdStr`的情况下，此字段将被忽略。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TRTCRoomId")]
        public long? TRTCRoomId{ get; set; }

        /// <summary>
        /// TRTC字符串类型房间号。
        /// 
        /// 在指定了`TRTCRoomIdStr`的情况下，会优先使用`TRTCRoomIdStr`作为实时录制拉TRTC流的TRTC房间号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TRTCRoomIdStr")]
        public string TRTCRoomIdStr{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "RoomId", this.RoomId);
            this.SetParamSimple(map, prefix + "RecordUserId", this.RecordUserId);
            this.SetParamSimple(map, prefix + "RecordUserSig", this.RecordUserSig);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamObj(map, prefix + "Concat.", this.Concat);
            this.SetParamObj(map, prefix + "Whiteboard.", this.Whiteboard);
            this.SetParamObj(map, prefix + "MixStream.", this.MixStream);
            this.SetParamArraySimple(map, prefix + "Extras.", this.Extras);
            this.SetParamSimple(map, prefix + "AudioFileNeeded", this.AudioFileNeeded);
            this.SetParamObj(map, prefix + "RecordControl.", this.RecordControl);
            this.SetParamSimple(map, prefix + "RecordMode", this.RecordMode);
            this.SetParamSimple(map, prefix + "ChatGroupId", this.ChatGroupId);
            this.SetParamSimple(map, prefix + "AutoStopTimeout", this.AutoStopTimeout);
            this.SetParamSimple(map, prefix + "ExtraData", this.ExtraData);
            this.SetParamSimple(map, prefix + "TRTCRoomId", this.TRTCRoomId);
            this.SetParamSimple(map, prefix + "TRTCRoomIdStr", this.TRTCRoomIdStr);
        }
    }
}

