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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class DescribeVertexDetailRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 点id列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VertexIds")]
        public string[] VertexIds{ get; set; }

        /// <summary>
        /// 事件id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncidentId")]
        public string IncidentId{ get; set; }

        /// <summary>
        /// 事件所在表名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string TableName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "VertexIds.", this.VertexIds);
            this.SetParamSimple(map, prefix + "IncidentId", this.IncidentId);
            this.SetParamSimple(map, prefix + "TableName", this.TableName);
        }
    }
}

