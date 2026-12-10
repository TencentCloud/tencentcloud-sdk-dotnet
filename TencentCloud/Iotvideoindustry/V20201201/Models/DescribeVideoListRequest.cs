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

namespace TencentCloud.Iotvideoindustry.V20201201.Models
{
    using System.Collections.Generic;

    public class DescribeVideoListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 偏移
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// 限制
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// 开始时间戳，秒级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// 结束时间戳，秒级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public long? EndTime{ get; set; }

        /// <summary>
        /// 设备Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceId")]
        public string DeviceId{ get; set; }

        /// <summary>
        /// 开始录制范围 开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartRecordTime")]
        public long? StartRecordTime{ get; set; }

        /// <summary>
        /// 开始录制范围 结束
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndRecordTime")]
        public long? EndRecordTime{ get; set; }

        /// <summary>
        /// 过期时间范围 开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartExpireTime")]
        public long? StartExpireTime{ get; set; }

        /// <summary>
        /// 过期时间范围 结束
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndExpireTime")]
        public long? EndExpireTime{ get; set; }

        /// <summary>
        /// 文件大小范围 开始 单位byte
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartFileSize")]
        public long? StartFileSize{ get; set; }

        /// <summary>
        /// 文件大小范围 结束 单位byte
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndFileSize")]
        public long? EndFileSize{ get; set; }

        /// <summary>
        /// 录制状态 99: 录制方已经回写状态 1: 开始录制了，等待回写 2: 已经到了时间模板的停止时间，在等待录制方回写
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsRecording")]
        public long? IsRecording{ get; set; }

        /// <summary>
        /// 通道ID默认必传
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        /// 录制计划ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlanId")]
        public string PlanId{ get; set; }

        /// <summary>
        /// 场景ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneId")]
        public long? SceneId{ get; set; }

        /// <summary>
        /// 告警ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarnId")]
        public long? WarnId{ get; set; }

        /// <summary>
        /// 录制类型 1: 联动计划录制 2: 告警录制
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordType")]
        public long?[] RecordType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "DeviceId", this.DeviceId);
            this.SetParamSimple(map, prefix + "StartRecordTime", this.StartRecordTime);
            this.SetParamSimple(map, prefix + "EndRecordTime", this.EndRecordTime);
            this.SetParamSimple(map, prefix + "StartExpireTime", this.StartExpireTime);
            this.SetParamSimple(map, prefix + "EndExpireTime", this.EndExpireTime);
            this.SetParamSimple(map, prefix + "StartFileSize", this.StartFileSize);
            this.SetParamSimple(map, prefix + "EndFileSize", this.EndFileSize);
            this.SetParamSimple(map, prefix + "IsRecording", this.IsRecording);
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "PlanId", this.PlanId);
            this.SetParamSimple(map, prefix + "SceneId", this.SceneId);
            this.SetParamSimple(map, prefix + "WarnId", this.WarnId);
            this.SetParamArraySimple(map, prefix + "RecordType.", this.RecordType);
        }
    }
}

