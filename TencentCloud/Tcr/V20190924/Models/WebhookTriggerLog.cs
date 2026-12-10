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

namespace TencentCloud.Tcr.V20190924.Models
{
    using System.Collections.Generic;

    public class WebhookTriggerLog : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 日志 Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// 触发器 Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerId")]
        public long? TriggerId{ get; set; }

        /// <summary>
        /// 事件类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventType")]
        public string EventType{ get; set; }

        /// <summary>
        /// 通知类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotifyType")]
        public string NotifyType{ get; set; }

        /// <summary>
        /// 详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Detail")]
        public string Detail{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreationTime")]
        public string CreationTime{ get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "TriggerId", this.TriggerId);
            this.SetParamSimple(map, prefix + "EventType", this.EventType);
            this.SetParamSimple(map, prefix + "NotifyType", this.NotifyType);
            this.SetParamSimple(map, prefix + "Detail", this.Detail);
            this.SetParamSimple(map, prefix + "CreationTime", this.CreationTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

