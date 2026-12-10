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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class DescribeDocRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>文档 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocId")]
        public string DocId{ get; set; }

        /// <summary>
        /// <p>所属知识库 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KbId")]
        public string KbId{ get; set; }

        /// <summary>
        /// <p>字段掩码：当前支持的 Path：DocLink.CosUrl，其他未列举的字段默认都返回</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadMask")]
        public FieldMask ReadMask{ get; set; }

        /// <summary>
        /// <p>空间ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceId")]
        public string SpaceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DocId", this.DocId);
            this.SetParamSimple(map, prefix + "KbId", this.KbId);
            this.SetParamObj(map, prefix + "ReadMask.", this.ReadMask);
            this.SetParamSimple(map, prefix + "SpaceId", this.SpaceId);
        }
    }
}

