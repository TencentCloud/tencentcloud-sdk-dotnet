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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class OperatorFilter : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 过滤字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 匹配的值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Values")]
        public string[] Values{ get; set; }

        /// <summary>
        /// 操作类型：
        /// 1：等于 field = value
        /// 2：大于 field > value
        /// 3：小于 field < value
        /// 4：大于等于 field >= value
        /// 5：小于等于 field <= value
        /// 6：不等于 field <> value
        /// 7：IN field IN (value1, value2...)
        /// 8：NOT IN field NOT IN (value1, value2...)
        /// 9：模糊匹配 field LIKE value
        /// 13：非模糊匹配 field NOT LIKE value
        /// 14：按位与 field & value = value
        /// 15：between and field between value1 and value2
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperatorType")]
        public ulong? OperatorType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArraySimple(map, prefix + "Values.", this.Values);
            this.SetParamSimple(map, prefix + "OperatorType", this.OperatorType);
        }
    }
}

