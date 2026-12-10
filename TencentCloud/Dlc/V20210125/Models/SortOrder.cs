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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class SortOrder : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// sort的数据表列名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Column")]
        public string Column{ get; set; }

        /// <summary>
        /// 按照升序或者降序进行排序
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortDirection")]
        public string SortDirection{ get; set; }

        /// <summary>
        /// null值放在开头或者末尾
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NullOrder")]
        public string NullOrder{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Column", this.Column);
            this.SetParamSimple(map, prefix + "SortDirection", this.SortDirection);
            this.SetParamSimple(map, prefix + "NullOrder", this.NullOrder);
        }
    }
}

