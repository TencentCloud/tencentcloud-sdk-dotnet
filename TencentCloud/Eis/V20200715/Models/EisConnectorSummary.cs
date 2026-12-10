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

namespace TencentCloud.Eis.V20200715.Models
{
    using System.Collections.Generic;

    public class EisConnectorSummary : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 连接器名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectorName")]
        public string ConnectorName{ get; set; }

        /// <summary>
        /// 连接器展示名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }

        /// <summary>
        /// 连接器对应企业
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Company")]
        public string Company{ get; set; }

        /// <summary>
        /// 连接器对应产品
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// 连接器版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectorVersion")]
        public string ConnectorVersion{ get; set; }

        /// <summary>
        /// 连接器创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ConnectorName", this.ConnectorName);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
            this.SetParamSimple(map, prefix + "Company", this.Company);
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamSimple(map, prefix + "ConnectorVersion", this.ConnectorVersion);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
        }
    }
}

