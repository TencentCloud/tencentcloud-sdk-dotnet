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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class DescribeExportConfsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>指定需要导出的配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExportConfContexts")]
        public ExportConfContext[] ExportConfContexts{ get; set; }

        /// <summary>
        /// <p>导出类型</p><p>枚举值：</p><ul><li>0： 全部配置</li><li>1： 只导出自定义和修改过的配置</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExportType")]
        public long? ExportType{ get; set; }

        /// <summary>
        /// <p>节点ip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// <p>配置组名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfGroupName")]
        public string ConfGroupName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArrayObj(map, prefix + "ExportConfContexts.", this.ExportConfContexts);
            this.SetParamSimple(map, prefix + "ExportType", this.ExportType);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "ConfGroupName", this.ConfGroupName);
        }
    }
}

