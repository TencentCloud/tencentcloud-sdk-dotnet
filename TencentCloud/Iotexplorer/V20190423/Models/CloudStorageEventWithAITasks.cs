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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class CloudStorageEventWithAITasks : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 事件起始时间（Unix 时间戳，秒级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public ulong? StartTime{ get; set; }

        /// <summary>
        /// 事件结束时间（Unix 时间戳，秒级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public ulong? EndTime{ get; set; }

        /// <summary>
        /// 事件缩略图
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Thumbnail")]
        public string Thumbnail{ get; set; }

        /// <summary>
        /// 事件ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventId")]
        public string EventId{ get; set; }

        /// <summary>
        /// 事件录像上传状态，Finished: 全部上传成功 Partial: 部分上传成功 Failed: 上传失败	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UploadStatus")]
        public string UploadStatus{ get; set; }

        /// <summary>
        /// 事件自定义数据	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public string Data{ get; set; }

        /// <summary>
        /// 事件关联的云存 AI 任务列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AITasks")]
        public CloudStorageAIServiceTask[] AITasks{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Thumbnail", this.Thumbnail);
            this.SetParamSimple(map, prefix + "EventId", this.EventId);
            this.SetParamSimple(map, prefix + "UploadStatus", this.UploadStatus);
            this.SetParamSimple(map, prefix + "Data", this.Data);
            this.SetParamArrayObj(map, prefix + "AITasks.", this.AITasks);
        }
    }
}

