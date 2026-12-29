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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class NotebookSchedulePolicy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>优先级，取值 p0~p9，p0 最高。只在 EnableQueue=true 时生效；不传就用资源组的默认优先级</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriorityClass")]
        public string PriorityClass{ get; set; }

        /// <summary>
        /// <p>资源组资源不足时是否排队。true：进入排队中（Pending）等待调度；false：直接失败。只支持包年包月，默认 false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableQueue")]
        public bool? EnableQueue{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PriorityClass", this.PriorityClass);
            this.SetParamSimple(map, prefix + "EnableQueue", this.EnableQueue);
        }
    }
}

