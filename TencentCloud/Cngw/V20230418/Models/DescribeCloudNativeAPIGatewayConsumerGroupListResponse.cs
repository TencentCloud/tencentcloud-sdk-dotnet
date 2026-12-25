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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class DescribeCloudNativeAPIGatewayConsumerGroupListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>普通查询返回合并列表及总数，保持原字段结构。存量组保留 cg-*，部门用 UUID；部门 Status 映射为 Enable/Disable（soft_deleted 原样），BindCount 为直属成员数，缺失时间返回空字符串。SourceType 保持公共资源来源语义，实例内部门为 Private，SyncedVersion 为空。授权资源查询仍为原组列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public CNAPIGwConsumerGroupList Result{ get; set; }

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
            this.SetParamObj(map, prefix + "Result.", this.Result);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

