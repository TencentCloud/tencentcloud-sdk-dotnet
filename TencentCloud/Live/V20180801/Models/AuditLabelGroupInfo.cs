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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class AuditLabelGroupInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>标签组中文名。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// <p>标签组英文名。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupEname")]
        public string GroupEname{ get; set; }

        /// <summary>
        /// <p>标签组描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupMsg")]
        public string GroupMsg{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "GroupEname", this.GroupEname);
            this.SetParamSimple(map, prefix + "GroupMsg", this.GroupMsg);
        }
    }
}

