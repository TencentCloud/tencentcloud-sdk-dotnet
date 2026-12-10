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

    public class VideoDownloadTask : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>下载任务 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DownloadTaskId")]
        public string DownloadTaskId{ get; set; }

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
        /// <p>通道编码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelCode")]
        public string ChannelCode{ get; set; }

        /// <summary>
        /// <p>设备名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// <p>设备编码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceCode")]
        public string DeviceCode{ get; set; }

        /// <summary>
        /// <p>任务状态（0：未执行；1：执行中；2 任务完成；<br>3：任务失败）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>下载录像时间段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoTimeSection")]
        public string VideoTimeSection{ get; set; }

        /// <summary>
        /// <p>倍速</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scale")]
        public long? Scale{ get; set; }

        /// <summary>
        /// <p>下载时长</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DownloadTime")]
        public long? DownloadTime{ get; set; }

        /// <summary>
        /// <p>录像大小</p><p>单位：字节（Byte）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoSize")]
        public long? VideoSize{ get; set; }

        /// <summary>
        /// <p>任务开始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>任务结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>文件下载地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileDownloadUrl")]
        public string FileDownloadUrl{ get; set; }

        /// <summary>
        /// <p>失败原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedReason")]
        public string FailedReason{ get; set; }

        /// <summary>
        /// <p>生命周期规则，热存天数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Expire")]
        public long? Expire{ get; set; }

        /// <summary>
        /// <p>mp4预览地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewUrl")]
        public string PreviewUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DownloadTaskId", this.DownloadTaskId);
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "ChannelName", this.ChannelName);
            this.SetParamSimple(map, prefix + "ChannelCode", this.ChannelCode);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "DeviceCode", this.DeviceCode);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "VideoTimeSection", this.VideoTimeSection);
            this.SetParamSimple(map, prefix + "Scale", this.Scale);
            this.SetParamSimple(map, prefix + "DownloadTime", this.DownloadTime);
            this.SetParamSimple(map, prefix + "VideoSize", this.VideoSize);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "FileDownloadUrl", this.FileDownloadUrl);
            this.SetParamSimple(map, prefix + "FailedReason", this.FailedReason);
            this.SetParamSimple(map, prefix + "Expire", this.Expire);
            this.SetParamSimple(map, prefix + "PreviewUrl", this.PreviewUrl);
        }
    }
}

