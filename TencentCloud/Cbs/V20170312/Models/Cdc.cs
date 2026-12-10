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

namespace TencentCloud.Cbs.V20170312.Models
{
    using System.Collections.Generic;

    public class Cdc : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 独享集群围笼ID。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CageId")]
        public string CageId{ get; set; }

        /// <summary>
        /// 独享集群状态。取值范围：<br><li>NORMAL：正常；</li><br><li>CLOSED：关闭，此时将不可使用该独享集群创建新的云硬盘；</li><br><li>FAULT：独享集群状态异常，此时独享集群将不可操作，腾讯云运维团队将会及时修复该集群；</li><br><li>ISOLATED：因未及时续费导致独享集群被隔离，此时将不可使用该独享集群创建新的云硬盘，对应的云硬盘也将不可操作。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CdcState")]
        public string CdcState{ get; set; }

        /// <summary>
        /// 独享集群所属的[可用区](/document/product/213/15753#ZoneInfo)ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// 独享集群实例名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CdcName")]
        public string CdcName{ get; set; }

        /// <summary>
        /// 独享集群的资源容量大小。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CdcResource")]
        public CdcSize CdcResource{ get; set; }

        /// <summary>
        /// 独享集群实例id。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CdcId")]
        public string CdcId{ get; set; }

        /// <summary>
        /// 独享集群类型。取值范围：<br><li>CLOUD_BASIC：表示普通云硬盘集群</li><br><li>CLOUD_PREMIUM：表示高性能云硬盘集群</li><br><li>CLOUD_SSD：SSD表示SSD云硬盘集群。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskType")]
        public string DiskType{ get; set; }

        /// <summary>
        /// 独享集群到期时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiredTime")]
        public string ExpiredTime{ get; set; }

        /// <summary>
        /// 存储池创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// 当前集群中已创建的云盘数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskNumber")]
        public ulong? DiskNumber{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CageId", this.CageId);
            this.SetParamSimple(map, prefix + "CdcState", this.CdcState);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "CdcName", this.CdcName);
            this.SetParamObj(map, prefix + "CdcResource.", this.CdcResource);
            this.SetParamSimple(map, prefix + "CdcId", this.CdcId);
            this.SetParamSimple(map, prefix + "DiskType", this.DiskType);
            this.SetParamSimple(map, prefix + "ExpiredTime", this.ExpiredTime);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "DiskNumber", this.DiskNumber);
        }
    }
}

