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

    public class AlterDMSDatabaseRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 当前名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentName")]
        public string CurrentName{ get; set; }

        /// <summary>
        /// schema名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchemaName")]
        public string SchemaName{ get; set; }

        /// <summary>
        /// 路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Location")]
        public string Location{ get; set; }

        /// <summary>
        /// 基础对象
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Asset")]
        public Asset Asset{ get; set; }

        /// <summary>
        /// 数据源连接名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceConnectionName")]
        public string DatasourceConnectionName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CurrentName", this.CurrentName);
            this.SetParamSimple(map, prefix + "SchemaName", this.SchemaName);
            this.SetParamSimple(map, prefix + "Location", this.Location);
            this.SetParamObj(map, prefix + "Asset.", this.Asset);
            this.SetParamSimple(map, prefix + "DatasourceConnectionName", this.DatasourceConnectionName);
        }
    }
}

