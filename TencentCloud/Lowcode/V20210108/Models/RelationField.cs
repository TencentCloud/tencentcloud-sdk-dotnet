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

namespace TencentCloud.Lowcode.V20210108.Models
{
    using System.Collections.Generic;

    public class RelationField : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 关联关系字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Field")]
        public string Field{ get; set; }

        /// <summary>
        /// 关联关系格式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Format")]
        public string Format{ get; set; }

        /// <summary>
        /// 关联数据源名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelateDataSourceName")]
        public string RelateDataSourceName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Field", this.Field);
            this.SetParamSimple(map, prefix + "Format", this.Format);
            this.SetParamSimple(map, prefix + "RelateDataSourceName", this.RelateDataSourceName);
        }
    }
}

