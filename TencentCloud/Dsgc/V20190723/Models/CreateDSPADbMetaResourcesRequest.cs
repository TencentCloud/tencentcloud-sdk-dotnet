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

    public class CreateDSPADbMetaResourcesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// DSPA实例ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DspaId")]
        public string DspaId{ get; set; }

        /// <summary>
        /// 资源类型，支持：cdb（云数据库 MySQL）、dcdb（TDSQL MySQL版）、mariadb（云数据库 MariaDB）、postgres（云数据库 PostgreSQL）、cynosdbpg（TDSQL-C PostgreSQL版）、cynosdbmysql（TDSQL-C MySQL版）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaType")]
        public string MetaType{ get; set; }

        /// <summary>
        /// 必填，云数据库资源列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudResourceItems")]
        public CloudResourceItem[] CloudResourceItems{ get; set; }

        /// <summary>
        /// 资源所处地域。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceRegion")]
        [System.Obsolete]
        public string ResourceRegion{ get; set; }

        /// <summary>
        /// 用来标记本次更新是否已经是最后一次，可选值：continue（后续还需要更新）、finished（本次是最后一次更新）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateStatus")]
        [System.Obsolete]
        public string UpdateStatus{ get; set; }

        /// <summary>
        /// 本次更新的ID号，用来标记一次完整的更新过程。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateId")]
        [System.Obsolete]
        public string UpdateId{ get; set; }

        /// <summary>
        /// 云上资源列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Items")]
        [System.Obsolete]
        public DspaCloudResourceMeta[] Items{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DspaId", this.DspaId);
            this.SetParamSimple(map, prefix + "MetaType", this.MetaType);
            this.SetParamArrayObj(map, prefix + "CloudResourceItems.", this.CloudResourceItems);
            this.SetParamSimple(map, prefix + "ResourceRegion", this.ResourceRegion);
            this.SetParamSimple(map, prefix + "UpdateStatus", this.UpdateStatus);
            this.SetParamSimple(map, prefix + "UpdateId", this.UpdateId);
            this.SetParamArrayObj(map, prefix + "Items.", this.Items);
        }
    }
}

