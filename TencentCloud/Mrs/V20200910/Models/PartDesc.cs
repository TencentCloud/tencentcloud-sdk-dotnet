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

namespace TencentCloud.Mrs.V20200910.Models
{
    using System.Collections.Generic;

    public class PartDesc : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 主要部位
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainDir")]
        public string MainDir{ get; set; }

        /// <summary>
        /// 部位
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Part")]
        public string Part{ get; set; }

        /// <summary>
        /// 次要部位
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondaryDir")]
        public string SecondaryDir{ get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MainDir", this.MainDir);
            this.SetParamSimple(map, prefix + "Part", this.Part);
            this.SetParamSimple(map, prefix + "SecondaryDir", this.SecondaryDir);
            this.SetParamSimple(map, prefix + "Type", this.Type);
        }
    }
}

