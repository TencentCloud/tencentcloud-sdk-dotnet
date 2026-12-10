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

namespace TencentCloud.Iss.V20230517.Models
{
    using System.Collections.Generic;

    public class VLPlanResultDetailInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>分析结果 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VLPlanResultId")]
        public string VLPlanResultId{ get; set; }

        /// <summary>
        /// <p>媒体类型，当前固定为 image</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediaType")]
        public string MediaType{ get; set; }

        /// <summary>
        /// <p>所属分析计划 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VLPlanId")]
        public string VLPlanId{ get; set; }

        /// <summary>
        /// <p>计划名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VLPlanName")]
        public string VLPlanName{ get; set; }

        /// <summary>
        /// <p>通道 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        /// <p>通道名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelName")]
        public string ChannelName{ get; set; }

        /// <summary>
        /// <p>设备 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceId")]
        public string DeviceId{ get; set; }

        /// <summary>
        /// <p>设备名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// <p>所属组织 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationId")]
        public string OrganizationId{ get; set; }

        /// <summary>
        /// <p>所属组织名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationName")]
        public string OrganizationName{ get; set; }

        /// <summary>
        /// <p>分析时间戳（秒）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VLResultTimestamp")]
        public long? VLResultTimestamp{ get; set; }

        /// <summary>
        /// <p>图片模式截图时间戳（秒）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotTimestamp")]
        public long? SnapshotTimestamp{ get; set; }

        /// <summary>
        /// <p>视频片段开始时间戳（秒）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoStartTimestamp")]
        public long? VideoStartTimestamp{ get; set; }

        /// <summary>
        /// <p>视频片段结束时间戳（秒）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoEndTimestamp")]
        public long? VideoEndTimestamp{ get; set; }

        /// <summary>
        /// <p>视频模式计费帧数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BilledFrameCount")]
        public long? BilledFrameCount{ get; set; }

        /// <summary>
        /// <p>AI 分析结果内容（JSON 字符串）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// <p>截图临时下载 URL（有效期 300 秒）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrl")]
        public string ImageUrl{ get; set; }

        /// <summary>
        /// <p>截图 URL 有效期（秒）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrlExpire")]
        public long? ImageUrlExpire{ get; set; }

        /// <summary>
        /// <p>创建时间，格式 2006-01-02 15:04:05</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// <p>更新时间，格式 2006-01-02 15:04:05</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedAt")]
        public string UpdatedAt{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VLPlanResultId", this.VLPlanResultId);
            this.SetParamSimple(map, prefix + "MediaType", this.MediaType);
            this.SetParamSimple(map, prefix + "VLPlanId", this.VLPlanId);
            this.SetParamSimple(map, prefix + "VLPlanName", this.VLPlanName);
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "ChannelName", this.ChannelName);
            this.SetParamSimple(map, prefix + "DeviceId", this.DeviceId);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "OrganizationId", this.OrganizationId);
            this.SetParamSimple(map, prefix + "OrganizationName", this.OrganizationName);
            this.SetParamSimple(map, prefix + "VLResultTimestamp", this.VLResultTimestamp);
            this.SetParamSimple(map, prefix + "SnapshotTimestamp", this.SnapshotTimestamp);
            this.SetParamSimple(map, prefix + "VideoStartTimestamp", this.VideoStartTimestamp);
            this.SetParamSimple(map, prefix + "VideoEndTimestamp", this.VideoEndTimestamp);
            this.SetParamSimple(map, prefix + "BilledFrameCount", this.BilledFrameCount);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "ImageUrl", this.ImageUrl);
            this.SetParamSimple(map, prefix + "ImageUrlExpire", this.ImageUrlExpire);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "UpdatedAt", this.UpdatedAt);
        }
    }
}

