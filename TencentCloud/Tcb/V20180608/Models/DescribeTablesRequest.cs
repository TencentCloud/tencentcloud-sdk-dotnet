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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class DescribeTablesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 分页条件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MgoLimit")]
        public long? MgoLimit{ get; set; }

        /// <summary>
        /// 实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tag")]
        public string Tag{ get; set; }

        /// <summary>
        /// 分页条件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MgoOffset")]
        public long? MgoOffset{ get; set; }

        /// <summary>
        /// 环境id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvId")]
        public string EnvId{ get; set; }

        /// <summary>
        /// MongoConnector
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MongoConnector")]
        public MongoConnector MongoConnector{ get; set; }

        /// <summary>
        /// 指定表名过滤，为空时返回所有表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableNames")]
        public string[] TableNames{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MgoLimit", this.MgoLimit);
            this.SetParamSimple(map, prefix + "Tag", this.Tag);
            this.SetParamSimple(map, prefix + "MgoOffset", this.MgoOffset);
            this.SetParamSimple(map, prefix + "EnvId", this.EnvId);
            this.SetParamObj(map, prefix + "MongoConnector.", this.MongoConnector);
            this.SetParamArraySimple(map, prefix + "TableNames.", this.TableNames);
        }
    }
}

