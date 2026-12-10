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

namespace TencentCloud.Kms.V20190118.Models
{
    using System.Collections.Generic;

    public class DescribeDataKeysRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>查询DataKey的ID列表，批量查询一次最多支持100个DataKeyId。可通过数据密钥列表接口获取或在控制台查看。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataKeyIds")]
        public string[] DataKeyIds{ get; set; }

        /// <summary>
        /// <p>可信服务成员账号信息,当前账号时管理员或者委派管理员时有效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberAccount")]
        public MemberAccount MemberAccount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "DataKeyIds.", this.DataKeyIds);
            this.SetParamObj(map, prefix + "MemberAccount.", this.MemberAccount);
        }
    }
}

