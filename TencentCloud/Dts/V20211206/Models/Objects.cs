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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class Objects : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>同步对象类型 Partial(部分对象)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>同步对象，当 Mode 为 Partial 时，不为空</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Databases")]
        public Database[] Databases{ get; set; }

        /// <summary>
        /// <p>高级对象类型，如function、procedure。注意：如果要迁移同步高级对象，此配置中应该包含对应的高级对象类型。当需要同步高级对象时，初始化类型必须包含结构初始化类型，即任务的Options.InitType字段值为Structure或Full</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedObjects")]
        public string[] AdvancedObjects{ get; set; }

        /// <summary>
        /// <p>此字段已废弃。对于临时表的同步应该使用Objects.Databases[n].Tables[n].TmpTables传入。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnlineDDL")]
        public OnlineDDL OnlineDDL{ get; set; }

        /// <summary>
        /// <p>库/表/视图级 DML/DDL 白名单</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabasesOpFilter")]
        public DBOpFilter[] DatabasesOpFilter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamArrayObj(map, prefix + "Databases.", this.Databases);
            this.SetParamArraySimple(map, prefix + "AdvancedObjects.", this.AdvancedObjects);
            this.SetParamObj(map, prefix + "OnlineDDL.", this.OnlineDDL);
            this.SetParamArrayObj(map, prefix + "DatabasesOpFilter.", this.DatabasesOpFilter);
        }
    }
}

