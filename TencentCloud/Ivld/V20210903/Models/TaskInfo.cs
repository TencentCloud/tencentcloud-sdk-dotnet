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

namespace TencentCloud.Ivld.V20210903.Models
{
    using System.Collections.Generic;

    public class TaskInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>描述任务名称，指定后可根据名称筛选</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskName")]
        public string TaskName{ get; set; }

        /// <summary>
        /// <p>媒资文件ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediaId")]
        public string MediaId{ get; set; }

        /// <summary>
        /// <p>任务执行状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStatus")]
        public long? TaskStatus{ get; set; }

        /// <summary>
        /// <p>任务进度，范围为[0，100]</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskProgress")]
        public float? TaskProgress{ get; set; }

        /// <summary>
        /// <p>任务执行时间</p><p>单位：秒</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskTimeCost")]
        public long? TaskTimeCost{ get; set; }

        /// <summary>
        /// <p>任务创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskCreateTime")]
        public string TaskCreateTime{ get; set; }

        /// <summary>
        /// <p>任务开始执行时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStartTime")]
        public string TaskStartTime{ get; set; }

        /// <summary>
        /// <p>任务失败原因</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedReason")]
        public string FailedReason{ get; set; }

        /// <summary>
        /// <p>任务执行时指定的先验知识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediaPreknownInfo")]
        public MediaPreknownInfo MediaPreknownInfo{ get; set; }

        /// <summary>
        /// <p>媒资文件名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediaName")]
        public string MediaName{ get; set; }

        /// <summary>
        /// <p>媒资自定义标签</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }

        /// <summary>
        /// <p>任务分析完成后的后调地址</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallbackURL")]
        public string CallbackURL{ get; set; }

        /// <summary>
        /// <p>任务对应的媒资文件元信息，仅在MediaType为Audio时有效</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioMetadata")]
        public AudioMetadata AudioMetadata{ get; set; }

        /// <summary>
        /// <p>任务对应的媒资文件元信息，仅在MediaType为Audio时有效</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageMetadata")]
        public ImageMetadata ImageMetadata{ get; set; }

        /// <summary>
        /// <p>任务对应的媒资文件元信息，仅在MediaType为Text时有效</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextMetadata")]
        public TextMetadata TextMetadata{ get; set; }

        /// <summary>
        /// <p>任务对应的媒资文件元信息，仅在MediaType为Video时有效</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metadata")]
        public MediaMetadata Metadata{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "TaskName", this.TaskName);
            this.SetParamSimple(map, prefix + "MediaId", this.MediaId);
            this.SetParamSimple(map, prefix + "TaskStatus", this.TaskStatus);
            this.SetParamSimple(map, prefix + "TaskProgress", this.TaskProgress);
            this.SetParamSimple(map, prefix + "TaskTimeCost", this.TaskTimeCost);
            this.SetParamSimple(map, prefix + "TaskCreateTime", this.TaskCreateTime);
            this.SetParamSimple(map, prefix + "TaskStartTime", this.TaskStartTime);
            this.SetParamSimple(map, prefix + "FailedReason", this.FailedReason);
            this.SetParamObj(map, prefix + "MediaPreknownInfo.", this.MediaPreknownInfo);
            this.SetParamSimple(map, prefix + "MediaName", this.MediaName);
            this.SetParamSimple(map, prefix + "Label", this.Label);
            this.SetParamSimple(map, prefix + "CallbackURL", this.CallbackURL);
            this.SetParamObj(map, prefix + "AudioMetadata.", this.AudioMetadata);
            this.SetParamObj(map, prefix + "ImageMetadata.", this.ImageMetadata);
            this.SetParamObj(map, prefix + "TextMetadata.", this.TextMetadata);
            this.SetParamObj(map, prefix + "Metadata.", this.Metadata);
        }
    }
}

