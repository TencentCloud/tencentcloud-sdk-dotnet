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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class CreateScheduleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>编排名称，最多128字符。同一个用户该名称唯一。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleName")]
        public string ScheduleName{ get; set; }

        /// <summary>
        /// <p>编排绑定的触发规则，当上传视频命中该规则到该对象时即触发编排。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Trigger")]
        public WorkflowTrigger Trigger{ get; set; }

        /// <summary>
        /// <p>编排任务列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Activities")]
        public Activity[] Activities{ get; set; }

        /// <summary>
        /// <p>媒体处理的文件输出存储位置。不填则继承 Trigger 中的存储位置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputStorage")]
        public TaskOutputStorage OutputStorage{ get; set; }

        /// <summary>
        /// <p>媒体处理生成的文件输出的目标目录，必须以 / 开头和结尾。如<code>/movie/201907/</code>。<br>如果不填，表示与触发文件所在的目录一致。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputDir")]
        public string OutputDir{ get; set; }

        /// <summary>
        /// <p>任务的事件通知配置，不填代表不获取事件通知。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskNotifyConfig")]
        public TaskNotifyConfig TaskNotifyConfig{ get; set; }

        /// <summary>
        /// <p>资源ID，需要保证对应资源是开启状态。默认为账号主资源ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ScheduleName", this.ScheduleName);
            this.SetParamObj(map, prefix + "Trigger.", this.Trigger);
            this.SetParamArrayObj(map, prefix + "Activities.", this.Activities);
            this.SetParamObj(map, prefix + "OutputStorage.", this.OutputStorage);
            this.SetParamSimple(map, prefix + "OutputDir", this.OutputDir);
            this.SetParamObj(map, prefix + "TaskNotifyConfig.", this.TaskNotifyConfig);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
        }
    }
}

