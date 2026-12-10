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

    public class BindDSPAResourceDatabasesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// DSPA实例ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DspaId")]
        public string DspaId{ get; set; }

        /// <summary>
        /// 数据库实例ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// 数据库实例类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaType")]
        public string MetaType{ get; set; }

        /// <summary>
        /// 绑定DB列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindDbItems")]
        public DbResourceItem[] BindDbItems{ get; set; }

        /// <summary>
        /// 解绑DB列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnbindDbItems")]
        public DbResourceItem[] UnbindDbItems{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DspaId", this.DspaId);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "MetaType", this.MetaType);
            this.SetParamArrayObj(map, prefix + "BindDbItems.", this.BindDbItems);
            this.SetParamArrayObj(map, prefix + "UnbindDbItems.", this.UnbindDbItems);
        }
    }
}

