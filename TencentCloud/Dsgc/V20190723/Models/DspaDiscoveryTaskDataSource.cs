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

namespace TencentCloud.Dsgc.V20190723.Models
{
    using System.Collections.Generic;

    public class DspaDiscoveryTaskDataSource : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数据源ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSourceId")]
        public string DataSourceId{ get; set; }

        /// <summary>
        /// 用于传入的数据源的条件，可以选择多个数据库，数据库之间通过逗号分隔，如果为空，默认是全部数据库
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Condition")]
        public string Condition{ get; set; }

        /// <summary>
        /// 代理地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyAddress")]
        public string[] ProxyAddress{ get; set; }

        /// <summary>
        /// 数据源名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSourceName")]
        public string DataSourceName{ get; set; }

        /// <summary>
        /// 资源所在地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceRegion")]
        public string ResourceRegion{ get; set; }

        /// <summary>
        /// 数据源类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSourceType")]
        public string DataSourceType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DataSourceId", this.DataSourceId);
            this.SetParamSimple(map, prefix + "Condition", this.Condition);
            this.SetParamArraySimple(map, prefix + "ProxyAddress.", this.ProxyAddress);
            this.SetParamSimple(map, prefix + "DataSourceName", this.DataSourceName);
            this.SetParamSimple(map, prefix + "ResourceRegion", this.ResourceRegion);
            this.SetParamSimple(map, prefix + "DataSourceType", this.DataSourceType);
        }
    }
}

