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

    public class InstanceAuditLogFilter : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>过滤项。目前支持以下搜索条件：</p><p>包含、不包含、包含（分词维度）、不包含（分词维度）: sql - SQL详情；alarmLevel - 告警等级；ruleTemplateId - 规则模板Id</p><p>等于、不等于、包含、不包含： host - 客户端地址； user - 用户名； dbName - 数据库名称；</p><p>等于、不等于： sqlType - SQL类型； errCode - 错误码； threadId - 线程ID；</p><p>范围搜索（时间类型统一为微秒）： execTime - 执行时间； lockWaitTime - 执行时间； ioWaitTime - IO等待时间； trxLivingTime - 事务持续时间； cpuTime - cpu时间； checkRows - 扫描行数； affectRows - 影响行数； sentRows - 返回行数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>过滤条件。支持以下条件：<br>WINC-包含（分词维度），<br>WEXC-不包含（分词维度）,<br>INC - 包含,<br>EXC - 不包含,<br>EQS - 等于,<br>NEQ - 不等于,<br>RA - 范围。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Compare")]
        public string Compare{ get; set; }

        /// <summary>
        /// <p>过滤的值。反向查询时，多个值之间是且的关系；正向查询时，多个值之间是或的关系。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string[] Value{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Compare", this.Compare);
            this.SetParamArraySimple(map, prefix + "Value.", this.Value);
        }
    }
}

