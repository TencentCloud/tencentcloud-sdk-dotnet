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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class ShipperTaskInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 投递任务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 投递信息ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShipperId")]
        public string ShipperId{ get; set; }

        /// <summary>
        /// 日志主题ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// 本批投递的日志的开始时间戳，毫秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RangeStart")]
        public long? RangeStart{ get; set; }

        /// <summary>
        /// 本批投递的日志的结束时间戳， 毫秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RangeEnd")]
        public long? RangeEnd{ get; set; }

        /// <summary>
        /// 本次投递任务的开始时间戳， 毫秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// 本次投递任务的结束时间戳， 毫秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public long? EndTime{ get; set; }

        /// <summary>
        /// 本次投递的结果。"success"，"running"，"failed"
        /// 
        /// - success：任务成功。
        /// - running：任务处理中。
        /// - failed：任务失败。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 结果的详细信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "ShipperId", this.ShipperId);
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamSimple(map, prefix + "RangeStart", this.RangeStart);
            this.SetParamSimple(map, prefix + "RangeEnd", this.RangeEnd);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Message", this.Message);
        }
    }
}

