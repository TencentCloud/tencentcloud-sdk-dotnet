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

namespace TencentCloud.Trtc.V20190722.Models
{
    using System.Collections.Generic;

    public class StartStreamIngestRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// TRTC的[SdkAppId](https://cloud.tencent.com/document/product/647/46351#sdkappid)，和TRTC的房间所对应的SdkAppId相同。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public ulong? SdkAppId{ get; set; }

        /// <summary>
        /// TRTC的[RoomId](https://cloud.tencent.com/document/product/647/46351#roomid)，录制的TRTC房间所对应的RoomId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomId")]
        public string RoomId{ get; set; }

        /// <summary>
        /// TRTC房间号的类型。
        /// 【*注意】必须和录制的房间所对应的RoomId类型相同:
        /// 0: 字符串类型的RoomId
        /// 1: 32位整型的RoomId（默认）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomIdType")]
        public ulong? RoomIdType{ get; set; }

        /// <summary>
        /// 输入在线媒体流机器人的UserId，用于进房发起拉流转推任务。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// 输入在线媒体流机器人UserId对应的校验签名，即UserId和UserSig相当于机器人进房的登录密码，具体计算方法请参考TRTC计算[UserSig](https://cloud.tencent.com/document/product/647/45910#UserSig)的方案。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserSig")]
        public string UserSig{ get; set; }

        /// <summary>
        /// 源流URL【必填】。如果是视频流，分辨率请保持不变，视频流的最大分辨率限制1080p，最大帧率限制30fps。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StreamUrl")]
        public string StreamUrl{ get; set; }

        /// <summary>
        /// TRTC房间权限加密串，只有在TRTC控制台启用了高级权限控制的时候需要携带，在TRTC控制台如果开启高级权限控制后，TRTC 的后台服务系统会校验一个叫做 [PrivateMapKey] 的“权限票据”，权限票据中包含了一个加密后的 RoomId 和一个加密后的“权限位列表”。由于 PrivateMapKey 中包含 RoomId，所以只提供了 UserSig 没有提供 PrivateMapKey 时，并不能进入指定的房间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateMapKey")]
        public string PrivateMapKey{ get; set; }

        /// <summary>
        /// 【本字段已废弃】视频编码参数。可选，如果不填，保持原始流的参数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoEncodeParams")]
        [System.Obsolete]
        public VideoEncodeParams VideoEncodeParams{ get; set; }

        /// <summary>
        /// 【本字段已废弃】音频编码参数。可选，如果不填，保持原始流的参数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioEncodeParams")]
        [System.Obsolete]
        public AudioEncodeParams AudioEncodeParams{ get; set; }

        /// <summary>
        /// 【本字段已废弃，请使用 StreamUrl 字段】源流URL，支持一个地址。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceUrl")]
        [System.Obsolete]
        public string[] SourceUrl{ get; set; }

        /// <summary>
        /// 指定视频从某个秒时间戳播放
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SeekSecond")]
        public long? SeekSecond{ get; set; }

        /// <summary>
        /// 开启自动旁路推流，请确认控制台已经开启该功能。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoPush")]
        public bool? AutoPush{ get; set; }

        /// <summary>
        /// 循环播放次数, 取值范围[-1, 1000],  默认1次。
        ///  - 0 无效值
        ///  - -1 循环播放, 需要主动调用停止接口或设置MaxDuration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepeatNum")]
        public long? RepeatNum{ get; set; }

        /// <summary>
        /// 循环播放最大时长,仅支持RepeatNum设置-1时生效，取值范围[1, 10080]，单位分钟。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxDuration")]
        public long? MaxDuration{ get; set; }

        /// <summary>
        /// 音量，取值范围[0, 200]，默认100，表示原音量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Volume")]
        public ulong? Volume{ get; set; }

        /// <summary>
        /// 开启播放进度回调, 默认false，当开启后，播放进度会通过trtc custom data 回调给播放端
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableProgress")]
        public bool? EnableProgress{ get; set; }

        /// <summary>
        /// 播放倍速，默认1.0，可取[0.5, 0.75, 1.0, 1.25, 1.5, 1.75, 2.0]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tempo")]
        public float? Tempo{ get; set; }

        /// <summary>
        /// 播放任务处于空闲状态的最大时长（秒）, 不填时任务会自适应销毁，可取[0, 600]，空闲状态超过设置的 IdleTimeout 后，该播放任务会自动销毁
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdleTimeout")]
        public long? IdleTimeout{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "RoomId", this.RoomId);
            this.SetParamSimple(map, prefix + "RoomIdType", this.RoomIdType);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "UserSig", this.UserSig);
            this.SetParamSimple(map, prefix + "StreamUrl", this.StreamUrl);
            this.SetParamSimple(map, prefix + "PrivateMapKey", this.PrivateMapKey);
            this.SetParamObj(map, prefix + "VideoEncodeParams.", this.VideoEncodeParams);
            this.SetParamObj(map, prefix + "AudioEncodeParams.", this.AudioEncodeParams);
            this.SetParamArraySimple(map, prefix + "SourceUrl.", this.SourceUrl);
            this.SetParamSimple(map, prefix + "SeekSecond", this.SeekSecond);
            this.SetParamSimple(map, prefix + "AutoPush", this.AutoPush);
            this.SetParamSimple(map, prefix + "RepeatNum", this.RepeatNum);
            this.SetParamSimple(map, prefix + "MaxDuration", this.MaxDuration);
            this.SetParamSimple(map, prefix + "Volume", this.Volume);
            this.SetParamSimple(map, prefix + "EnableProgress", this.EnableProgress);
            this.SetParamSimple(map, prefix + "Tempo", this.Tempo);
            this.SetParamSimple(map, prefix + "IdleTimeout", this.IdleTimeout);
        }
    }
}

