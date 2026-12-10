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

    public class OwnerDifference : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// owner不一致的pg对象所在库
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Db")]
        public string Db{ get; set; }

        /// <summary>
        /// owner不一致的pg对象所在schema
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Schema")]
        public string Schema{ get; set; }

        /// <summary>
        /// owner不一致的pg对象名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectName")]
        public string ObjectName{ get; set; }

        /// <summary>
        /// owner不一致的pg对象类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectType")]
        public string ObjectType{ get; set; }

        /// <summary>
        /// 源库对象owner
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcOwner")]
        public string SrcOwner{ get; set; }

        /// <summary>
        /// 目标库对象owner
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstOwner")]
        public string DstOwner{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Db", this.Db);
            this.SetParamSimple(map, prefix + "Schema", this.Schema);
            this.SetParamSimple(map, prefix + "ObjectName", this.ObjectName);
            this.SetParamSimple(map, prefix + "ObjectType", this.ObjectType);
            this.SetParamSimple(map, prefix + "SrcOwner", this.SrcOwner);
            this.SetParamSimple(map, prefix + "DstOwner", this.DstOwner);
        }
    }
}

