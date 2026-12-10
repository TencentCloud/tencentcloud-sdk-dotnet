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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class DescribeDBInstancesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>项目 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public long? ProjectId{ get; set; }

        /// <summary>
        /// <p>实例类型，可取值：1 - 主实例，2 - 灾备实例，3 - 只读实例。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTypes")]
        public ulong?[] InstanceTypes{ get; set; }

        /// <summary>
        /// <p>实例的内网 IP 地址。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vips")]
        public string[] Vips{ get; set; }

        /// <summary>
        /// <p>实例状态，可取值：<br>0 - 创建中<br>1 - 运行中<br>4 - 正在进行隔离操作<br>5 - 已隔离（可在回收站恢复开机）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong?[] Status{ get; set; }

        /// <summary>
        /// <p>偏移量，默认值为 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>单次请求返回的数量，默认值为 20，最大值为 2000。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>安全组 ID。当使用安全组 ID 为过滤条件时，需指定 WithSecurityGroup 参数为 1。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupId")]
        public string SecurityGroupId{ get; set; }

        /// <summary>
        /// <p>付费类型，可取值：0 - 包年包月，1 - 小时计费。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayTypes")]
        public ulong?[] PayTypes{ get; set; }

        /// <summary>
        /// <p>实例名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceNames")]
        public string[] InstanceNames{ get; set; }

        /// <summary>
        /// <p>实例任务状态，可能取值：<br>0 - 没有任务<br>1 - 升级中<br>2 - 数据导入中<br>3 - 开放Slave中<br>4 - 外网访问开通中<br>5 - 批量操作执行中<br>6 - 回档中<br>7 - 外网访问关闭中<br>8 - 密码修改中<br>9 - 实例名修改中<br>10 - 重启中<br>12 - 自建迁移中<br>13 - 删除库表中<br>14 - 灾备实例创建同步中<br>15 - 升级待切换<br>16 - 升级切换中<br>17 - 升级切换完成<br>19 - 参数设置待执行<br>34 - 原地升级待执行</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStatus")]
        public ulong?[] TaskStatus{ get; set; }

        /// <summary>
        /// <p>实例数据库引擎版本，可能取值：5.1、5.5、5.6 和 5.7。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineVersions")]
        public string[] EngineVersions{ get; set; }

        /// <summary>
        /// <p>私有网络的 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcIds")]
        public ulong?[] VpcIds{ get; set; }

        /// <summary>
        /// <p>可用区的 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneIds")]
        public ulong?[] ZoneIds{ get; set; }

        /// <summary>
        /// <p>子网 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetIds")]
        public ulong?[] SubnetIds{ get; set; }

        /// <summary>
        /// <p>是否锁定标记，可选值：0 - 不锁定，1 - 锁定，默认为0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CdbErrors")]
        public long?[] CdbErrors{ get; set; }

        /// <summary>
        /// <p>返回结果集排序的字段，目前支持：&quot;instanceId&quot;，&quot;instanceName&quot;，&quot;createTime&quot;，&quot;deadlineTime&quot;。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderBy")]
        public string OrderBy{ get; set; }

        /// <summary>
        /// <p>返回结果集排序方式。目前支持值：&quot;ASC&quot; - 表示升序，&quot;DESC&quot; - 表示降序，默认为 &quot;DESC&quot;。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderDirection")]
        public string OrderDirection{ get; set; }

        /// <summary>
        /// <p>是否以安全组 ID 为过滤条件。<br>说明：0表示否，1表示是。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WithSecurityGroup")]
        public long? WithSecurityGroup{ get; set; }

        /// <summary>
        /// <p>是否包含独享集群详细信息，可取值：0 - 不包含，1 - 包含。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WithExCluster")]
        public long? WithExCluster{ get; set; }

        /// <summary>
        /// <p>独享集群 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExClusterId")]
        public string ExClusterId{ get; set; }

        /// <summary>
        /// <p>实例 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIds")]
        public string[] InstanceIds{ get; set; }

        /// <summary>
        /// <p>初始化标记，可取值：0 - 未初始化，1 - 初始化。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InitFlag")]
        public long? InitFlag{ get; set; }

        /// <summary>
        /// <p>是否包含灾备关系对应的实例，可取值：0 - 不包含，1 - 包含。默认取值为1。如果拉取主实例，则灾备关系的数据在DrInfo字段中， 如果拉取灾备实例， 则灾备关系的数据在MasterInfo字段中。灾备关系中只包含部分基本的数据，详细的数据需要自行调接口拉取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WithDr")]
        public long? WithDr{ get; set; }

        /// <summary>
        /// <p>是否包含只读实例，可取值：0 - 不包含，1 - 包含。默认取值为1。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WithRo")]
        public long? WithRo{ get; set; }

        /// <summary>
        /// <p>是否包含主实例，可取值：0 - 不包含，1 - 包含。默认取值为1。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WithMaster")]
        public long? WithMaster{ get; set; }

        /// <summary>
        /// <p>置放群组ID列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployGroupIds")]
        public string[] DeployGroupIds{ get; set; }

        /// <summary>
        /// <p>是否以标签键为过滤条件。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagKeysForSearch")]
        public string[] TagKeysForSearch{ get; set; }

        /// <summary>
        /// <p>金融围拢 ID 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CageIds")]
        public string[] CageIds{ get; set; }

        /// <summary>
        /// <p>标签值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValues")]
        public string[] TagValues{ get; set; }

        /// <summary>
        /// <p>私有网络字符型vpcId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqueVpcIds")]
        public string[] UniqueVpcIds{ get; set; }

        /// <summary>
        /// <p>私有网络字符型subnetId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqSubnetIds")]
        public string[] UniqSubnetIds{ get; set; }

        /// <summary>
        /// <p>标签键值<br>请注意，创建中的实例无法查询到标签。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>数据库代理 IP 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyVips")]
        public string[] ProxyVips{ get; set; }

        /// <summary>
        /// <p>数据库代理 ID 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyIds")]
        public string[] ProxyIds{ get; set; }

        /// <summary>
        /// <p>数据库引擎类型。可选值为：InnoDB、RocksDB。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineTypes")]
        public string[] EngineTypes{ get; set; }

        /// <summary>
        /// <p>是否获取云盘版实例节点信息，可填：true 或 false。默认为 false。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryClusterInfo")]
        public bool? QueryClusterInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamArraySimple(map, prefix + "InstanceTypes.", this.InstanceTypes);
            this.SetParamArraySimple(map, prefix + "Vips.", this.Vips);
            this.SetParamArraySimple(map, prefix + "Status.", this.Status);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "SecurityGroupId", this.SecurityGroupId);
            this.SetParamArraySimple(map, prefix + "PayTypes.", this.PayTypes);
            this.SetParamArraySimple(map, prefix + "InstanceNames.", this.InstanceNames);
            this.SetParamArraySimple(map, prefix + "TaskStatus.", this.TaskStatus);
            this.SetParamArraySimple(map, prefix + "EngineVersions.", this.EngineVersions);
            this.SetParamArraySimple(map, prefix + "VpcIds.", this.VpcIds);
            this.SetParamArraySimple(map, prefix + "ZoneIds.", this.ZoneIds);
            this.SetParamArraySimple(map, prefix + "SubnetIds.", this.SubnetIds);
            this.SetParamArraySimple(map, prefix + "CdbErrors.", this.CdbErrors);
            this.SetParamSimple(map, prefix + "OrderBy", this.OrderBy);
            this.SetParamSimple(map, prefix + "OrderDirection", this.OrderDirection);
            this.SetParamSimple(map, prefix + "WithSecurityGroup", this.WithSecurityGroup);
            this.SetParamSimple(map, prefix + "WithExCluster", this.WithExCluster);
            this.SetParamSimple(map, prefix + "ExClusterId", this.ExClusterId);
            this.SetParamArraySimple(map, prefix + "InstanceIds.", this.InstanceIds);
            this.SetParamSimple(map, prefix + "InitFlag", this.InitFlag);
            this.SetParamSimple(map, prefix + "WithDr", this.WithDr);
            this.SetParamSimple(map, prefix + "WithRo", this.WithRo);
            this.SetParamSimple(map, prefix + "WithMaster", this.WithMaster);
            this.SetParamArraySimple(map, prefix + "DeployGroupIds.", this.DeployGroupIds);
            this.SetParamArraySimple(map, prefix + "TagKeysForSearch.", this.TagKeysForSearch);
            this.SetParamArraySimple(map, prefix + "CageIds.", this.CageIds);
            this.SetParamArraySimple(map, prefix + "TagValues.", this.TagValues);
            this.SetParamArraySimple(map, prefix + "UniqueVpcIds.", this.UniqueVpcIds);
            this.SetParamArraySimple(map, prefix + "UniqSubnetIds.", this.UniqSubnetIds);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamArraySimple(map, prefix + "ProxyVips.", this.ProxyVips);
            this.SetParamArraySimple(map, prefix + "ProxyIds.", this.ProxyIds);
            this.SetParamArraySimple(map, prefix + "EngineTypes.", this.EngineTypes);
            this.SetParamSimple(map, prefix + "QueryClusterInfo", this.QueryClusterInfo);
        }
    }
}

