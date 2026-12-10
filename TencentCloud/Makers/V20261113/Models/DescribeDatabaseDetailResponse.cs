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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class DescribeDatabaseDetailResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>平台托管 PostgreSQL 的库 ID。</p><p>平台托管 PostgreSQL 的库 ID，makers- 加 8 位小写字母或数字</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseId")]
        public string DatabaseId{ get; set; }

        /// <summary>
        /// <p>数据库名称。</p><p>数据库名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>数据库展示名称。</p><p>展示名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }

        /// <summary>
        /// <p>生效套餐，配额按此套餐计算。</p><p>按站点推导的套餐。plan-free、plan-makers-pro、plan-makers-business。库数上限按这个套餐算</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Plan")]
        public string Plan{ get; set; }

        /// <summary>
        /// <p>数据库所在地域，不是公共请求接入地域。</p><p>库所在地域。ap-guangzhou、ap-singapore。这是库地域，不是公共参数 Region</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>数据库归属工作空间。</p><p>库归属站点</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>库状态：CREATING、READY、MIGRATING、DELETING、DELETED 或 FAILED。</p><p>库状态。CREATING、READY、MIGRATING、DELETING、DELETED、FAILED</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>建库失败码，例如 ProvisionFailed；成功时为 null。</p><p>失败码。成功时为空</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureCode")]
        public string FailureCode{ get; set; }

        /// <summary>
        /// <p>是否因存储超限被设为只读；读取失败时为 false。</p><p>存储达到配额、库已被设为只读时为 true。查询失败按 false</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageOverLimit")]
        public bool? StorageOverLimit{ get; set; }

        /// <summary>
        /// <p>Data API 主机名；不可用时不返回。</p><p>Data API 主机名。未知地域时不返回</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataApiHost")]
        public string DataApiHost{ get; set; }

        /// <summary>
        /// <p>Data API 地址；不可用时不返回。</p><p>Data API 地址，https://{DataApiHost}/rest/v1。未知地域时不返回</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataApiUrl")]
        public string DataApiUrl{ get; set; }

        /// <summary>
        /// <p>Data API 可公开密钥，以 pk_ 开头；没有时不返回。</p><p>Data API 可公开密钥，pk_ 开头。台账里没有时不返回。sk_ 只在 RevealDatabaseCredential 下发</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishableKey")]
        public string PublishableKey{ get; set; }

        /// <summary>
        /// <p>创建时间。</p><p>创建时间，ISO 8601</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedOn")]
        public string CreatedOn{ get; set; }

        /// <summary>
        /// <p>最后修改时间。</p><p>最后修改时间，ISO 8601</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifiedOn")]
        public string ModifiedOn{ get; set; }

        /// <summary>
        /// <p>数据库实际磁盘用量（字节）；仅 READY 且读到用量时返回，缺省不等于 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageUsedBytes")]
        public long? StorageUsedBytes{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DatabaseId", this.DatabaseId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
            this.SetParamSimple(map, prefix + "Plan", this.Plan);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "FailureCode", this.FailureCode);
            this.SetParamSimple(map, prefix + "StorageOverLimit", this.StorageOverLimit);
            this.SetParamSimple(map, prefix + "DataApiHost", this.DataApiHost);
            this.SetParamSimple(map, prefix + "DataApiUrl", this.DataApiUrl);
            this.SetParamSimple(map, prefix + "PublishableKey", this.PublishableKey);
            this.SetParamSimple(map, prefix + "CreatedOn", this.CreatedOn);
            this.SetParamSimple(map, prefix + "ModifiedOn", this.ModifiedOn);
            this.SetParamSimple(map, prefix + "StorageUsedBytes", this.StorageUsedBytes);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

