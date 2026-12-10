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

    public class ModifyStreamLinkEventRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 媒体传输事件Event Id。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventId")]
        public string EventId{ get; set; }

        /// <summary>
        /// 需要修改的事件名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventName")]
        public string EventName{ get; set; }

        /// <summary>
        /// Event的描述信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EventId", this.EventId);
            this.SetParamSimple(map, prefix + "EventName", this.EventName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
        }
    }
}

