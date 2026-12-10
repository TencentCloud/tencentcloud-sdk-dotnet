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

namespace TencentCloud.Wedata.V20250806.Models
{
    using System.Collections.Generic;

    public class SubjectInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 主体类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubjectType")]
        public string SubjectType{ get; set; }

        /// <summary>
        /// 主题类型展示名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubjectTypeDisplayName")]
        public string SubjectTypeDisplayName{ get; set; }

        /// <summary>
        /// 主体id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubjectValue")]
        public string SubjectValue{ get; set; }

        /// <summary>
        /// 主体名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubjectValueDisplayName")]
        public string SubjectValueDisplayName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SubjectType", this.SubjectType);
            this.SetParamSimple(map, prefix + "SubjectTypeDisplayName", this.SubjectTypeDisplayName);
            this.SetParamSimple(map, prefix + "SubjectValue", this.SubjectValue);
            this.SetParamSimple(map, prefix + "SubjectValueDisplayName", this.SubjectValueDisplayName);
        }
    }
}

