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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class BinlogConfigInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>binlog保留时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BinlogSaveDays")]
        public long? BinlogSaveDays{ get; set; }

        /// <summary>
        /// <p>binlog异地地域备份是否开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BinlogCrossRegionsEnable")]
        public string BinlogCrossRegionsEnable{ get; set; }

        /// <summary>
        /// <p>binlog异地地域</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BinlogCrossRegions")]
        public string[] BinlogCrossRegions{ get; set; }

        /// <summary>
        /// <p>跨地域备份保留时间</p><p>单位：天</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BinlogCrossRegionSaveDays")]
        public long? BinlogCrossRegionSaveDays{ get; set; }

        /// <summary>
        /// <p>保险箱信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoCopyVaults")]
        public CreateBackupVaultItem[] AutoCopyVaults{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BinlogSaveDays", this.BinlogSaveDays);
            this.SetParamSimple(map, prefix + "BinlogCrossRegionsEnable", this.BinlogCrossRegionsEnable);
            this.SetParamArraySimple(map, prefix + "BinlogCrossRegions.", this.BinlogCrossRegions);
            this.SetParamSimple(map, prefix + "BinlogCrossRegionSaveDays", this.BinlogCrossRegionSaveDays);
            this.SetParamArrayObj(map, prefix + "AutoCopyVaults.", this.AutoCopyVaults);
        }
    }
}

